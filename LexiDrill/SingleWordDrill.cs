using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TranscribeCppSharp;
using TranscribeCppSharp.Cli;
using Transcriber;
using static LexiDrill.SingleWordDrill;
using static TranscribeCppSharp.Cli.TranscribeCommand;

namespace LexiDrill
{
    public partial class SingleWordDrill : Form
    {
        public SingleWordDrill()
        {
            InitializeComponent();
            LoadConfig();
            rec.StartSegment = () =>
            {
                startReactionTime = DateTime.Now.Subtract(startTimestamp);
            };
            rec.NewSegment = (seg) =>
            {
                reactionTime = DateTime.Now.Subtract(startTimestamp);
                var data = rec.vadAccumBytes.ToArray();
                lock (decodeQueue)
                    decodeQueue.Enqueue((data, rec.WaveFormat, seg.Duration(rec.WaveFormat.SampleRate)));
            };

            LoadHomophones();
            LoadMinimalPairHomophones();
        }

        private void LoadHomophones()
        {
            //var doc = XDocument.Parse(Helpers.ReadEmbeddedResourceasText("english_homophones_200.xml"));
            var doc = XDocument.Load("Data\\homophones.xml");
            foreach (var item in doc.Descendants("pair"))
            {
                var words = item.Elements("word").Select(z => z.Value).ToArray();
                if (!homophones.ContainsKey(words[0]))
                    homophones.Add(words[0], words[1]);
                if (!homophones.ContainsKey(words[1]))
                    homophones.Add(words[1], words[0]);
            }
        }

        private void LoadMinimalPairHomophones()
        {
            //var doc = XDocument.Parse(Helpers.ReadEmbeddedResourceasText("minimal_pair_homophones.xml"));
            var doc = XDocument.Load("Data\\minimal_pair_homophones.xml");
            foreach (var item in doc.Descendants("pair"))
            {
                var words = item.Elements("word").Select(z => z.Value).ToArray();
                if (!homophones.ContainsKey(words[0]))
                    homophones.Add(words[0], words[1]);
                if (!homophones.ContainsKey(words[1]))
                    homophones.Add(words[1], words[0]);
            }
        }

        public Dictionary<string, string> homophones = new Dictionary<string, string>();

        Queue<(byte[], WaveFormat, TimeSpan)> decodeQueue = new();
        TimeSpan reactionTime;
        TimeSpan startReactionTime;
        public class Word
        {
            public string Name;
            public string[] Synonyms;
            public List<string> Translates = new List<string>();
        }

        List<Word> words = new List<Word>();
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Xml files (*.xml)|*.xml";
            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            var doc = XDocument.Load(ofd.FileName);
            var nodeName = doc.Root.Elements().First().Name.LocalName;
            var names = doc.Root.Elements().First().Elements().Select(z => z.Name.LocalName).Distinct().ToArray();
            var langNode1 = names[0];
            var langNode2 = names[1];
            var d = AutoDialog.DialogHelpers.StartDialog();
            var itemNodeName = d.AddString("Word node name", nodeName);

            var node1 = d.AddString("Language 1", langNode1);
            var node2 = d.AddString("Language 2", langNode2);

            if (!d.ShowDialog())
                return;

            LoadDataset(doc, langNode1, langNode2, itemNodeName.Value);
        }

        private void LoadDataset(XDocument doc, bool reversed = false)//autodetect
        {
            var nodeName = doc.Root.Elements().First().Name.LocalName;
            var names = doc.Root.Elements().First().Elements().Select(z => z.Name.LocalName).Distinct().ToArray();
            var langNode1 = names[0];
            var langNode2 = names[1];
            if (reversed)
                (langNode1, langNode2) = (langNode2, langNode1);

            words.Clear();

            foreach (var item in doc.Descendants(nodeName))
            {
                var word = item.Element(langNode1).Value;
                words.Add(new Word() { Name = word });
                foreach (var titem in item.Elements(langNode2))
                {
                    words.Last().Translates.Add(titem.Value);
                }
            }
            toolStripStatusLabel1.Text = $"Words: {words.Count}";
        }

        private void LoadDataset(XDocument doc, string langNode1, string langNode2, string nodeName)
        {
            words.Clear();

            foreach (var item in doc.Descendants(nodeName))
            {
                var word = item.Element(langNode1).Value;
                words.Add(new Word() { Name = word });
                foreach (var titem in item.Elements(langNode2))
                {
                    words.Last().Translates.Add(titem.Value);
                }
            }
            toolStripStatusLabel1.Text = $"Words: {words.Count}";
        }

        public void LoadConfig()
        {
            if (!File.Exists("config.xml"))
                return;

            var doc = XDocument.Load("config.xml");
            foreach (var item in doc.Descendants("setting"))
            {
                var name = item.Attribute("name").Value;
                switch (name)
                {
                    case "ggufPath":
                        Configs.GGUFPath = item.Value;
                        break;
                    case "autoTranscribing":
                        Configs.AutoTranscribing = bool.Parse(item.Value);
                        break;
                    case "runtimeTranscribing":
                        Configs.RuntimeTranscribing = bool.Parse(item.Value);
                        break;
                    case "runtimeSlicing":
                        Configs.RuntimeSlicing = bool.Parse(item.Value);
                        break;
                }
            }
        }

        Session RuntimeSession;
        StreamSTTMicrophoneRecorder rec = new StreamSTTMicrophoneRecorder();
        Random rand = new Random();
        public class WordStat
        {
            public int Showed;
            public int Errors;
        }
        //make lru cache
        Dictionary<Word, WordStat> stat = new Dictionary<Word, WordStat>();

        NewWordStrategyEnum newWordStrategy;
        enum NewWordStrategyEnum
        {
            Random, LRU, HighestErrorRateWord
        }
        int reactionTimeModeIdx;
        private void toolStripButton2_Click(object sender, EventArgs e)
        {

            var d = AutoDialog.DialogHelpers.StartDialog();
            var newWordStrategyProp = d.AddOptions("Strategy", ["random", "last recently used", "Highest error rate word"], 0);
            var reactionTimeMeasureMode = d.AddOptions("Reaction time mode", ["start", "end"], 0);
            if (!d.ShowDialog())
                return;

            newWordStrategy = (NewWordStrategyEnum)(newWordStrategyProp.ValueIdx);
            reactionTimeModeIdx = reactionTimeMeasureMode.ValueIdx;

            currentWord = GetWord();
            if (Configs.RuntimeTranscribing)
            {
                if (model == null)
                {
                    model = TranscribeCommand.LoadModel(Configs.GGUFPath);
                }
                RuntimeSession = model.CreateSession();
                rec.STTStream = RuntimeSession.CreateStream();
                rec.STTStream.Begin();
            }

            toolStripStatusLabel1.Text = "Recording...";
            rec.TextChanged = () =>
            {

                toolStripStatusLabel1.Text = "Current transcription: " + rec.CurrentText;
            };

            sessionStartTimestamp = DateTime.Now;
            currentStreak = 0;
            rec.StartRecording();
        }

        DateTime startTimestamp;
        DateTime sessionStartTimestamp;

        private Word GetWord()
        {
            var max = 0;
            if (stat.Any())
                max = stat.Max(z => z.Value.Showed);

            var r = words[rand.Next(words.Count)];

            if (newWordStrategy == NewWordStrategyEnum.HighestErrorRateWord)
            {
                if (stat.Any())
                {
                    var maxErrors = stat.OrderByDescending(z => z.Value.Errors).First();
                    r = maxErrors.Key;
                }

            }
            else

                if (newWordStrategy == NewWordStrategyEnum.LRU)
            {

            }
            //update stat
            if (!stat.ContainsKey(r))
            {
                stat.Add(r, new WordStat() { Showed = 1 });
            }
            else
                stat[r].Showed++;
            label1.Text = r.Translates[rand.Next(r.Translates.Count)];
            startTimestamp = DateTime.Now;
            return r;
        }

        Word currentWord;
        List<double> reactionsTime = new List<double>();

        private async void timer1_Tick(object sender, EventArgs e)
        {
            if (rec.IsRecording)
            {
                var duration = DateTime.Now.Subtract(sessionStartTimestamp);
                toolStripStatusLabel3.Text = $"Session time: {(int)duration.TotalMinutes}:{duration.Seconds:D2}";
                toolStripStatusLabel4.Text = $"Streak: {currentStreak} (Best: {bestStreak})";
            }

            bool tr = false;
            dynamic deq = null;
            lock (decodeQueue)
                if (decodeQueue.Any())
                {
                    deq = decodeQueue.Dequeue();
                    tr = true;

                }

            if (tr)
            {
                string res = await DecodeRawWav(deq.Item1, rec.WaveFormat);
                res = res.ToLower().Trim();
                var puncts = res.Where(z => char.IsPunctuation(z)).ToArray();
                foreach (var item in puncts)
                {
                    res = res.Replace(item + string.Empty, string.Empty);
                }

                var result = AreWordsEqual(currentWord, res);
                res = result.Item2;
                var localReactionTime = startReactionTime;
                if (reactionTimeModeIdx == 1)
                    localReactionTime = reactionTime;

                reactionsTime.Add(localReactionTime.TotalSeconds);

                var lvi = new ListViewItem([currentWord.Name.ToLower().Trim(), res, string.Join(", ", currentWord.Translates), $"{((int)localReactionTime.TotalSeconds)}s {localReactionTime.Milliseconds}ms"]);
                if (result.Item1)
                {
                    scores++;
                    lastWasGood = true;
                    if (lastWasGood)
                        currentStreak++;
                    lvi.BackColor = Color.LightGreen;
                }
                else
                {
                    currentStreak = 0;
                    lastWasGood = false;
                    stat[currentWord].Errors++;
                    lvi.BackColor = Color.Pink;
                }
                bestStreak = Math.Max(bestStreak, currentStreak);

                listView1.Items.Insert(0, lvi);
                currentWord = GetWord();

                totalAsked++;
                var perc = scores / (double)totalAsked;
                label2.Text = "Scores: " + scores + " / " + totalAsked + " (" + Math.Round(perc * 100.0, 2) + "%)";
                var medianReaction = StatsExtensions.GetP50(reactionsTime);
                label3.Text = "Median reaction: " + Math.Round(medianReaction, 3) + "sec";
            }
        }

        private (bool, string) AreWordsEqual(Word word, string res)
        {

            var v = word.Name.ToLower().Trim();

            var split1 = v.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var split2 = res.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            StringBuilder corrected = new StringBuilder();
            if (split1.Any(z => homophones.ContainsKey(z)))
            {
                //iterate all pairs
                if (split1.Length != split2.Length)
                    return (false, res);
                for (int i = 0; i < split1.Length; i++)
                {
                    var w1 = split1[i];
                    var w2 = split2[i];
                    if (w1 == w2)
                    {
                        corrected.Append(w1);
                        corrected.Append(" ");
                        continue;
                    }

                    if (!homophones.ContainsKey(w1))
                        return (false, res);

                    if (homophones[w1] != w2)
                        return (false, res);

                    corrected.Append(w1);
                    corrected.Append(" ");
                }
                return (true, corrected.ToString().Trim());
            }
            //todo check homophones here
            return (currentWord.Name.ToLower().Trim() == res, res);
        }

        int scores = 0;
        int bestStreak = 0;
        int currentStreak = 0;
        int totalAsked = 0;
        bool lastWasGood = false;
        static async Task<string> DecodeRawWav(byte[] data, WaveFormat format)
        {
            MemoryStream ms = new MemoryStream();
            using (WaveFileWriter writer = new WaveFileWriter(ms, format))
            {
                writer.Write(data, 0, data.Length);
            }

            return await System.Threading.Tasks.Task.Run(() =>
            {
                var source = WavPcmSourceExt.TryOpen(ms.ToArray());
                return TranscribeCommand.DecodeWavFile(Configs.GGUFPath, source);
            });

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            rec.StopRecording();
            toolStripStatusLabel1.Text = "Stopped.";
        }

        private void singleWordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            words.Clear();
            var doc = XDocument.Load("Data\\vocabulary-b2-en-ru-v2.xml");
            foreach (var item in doc.Descendants("word"))
            {
                var word = item.Element("en").Value;
                words.Add(new Word() { Name = word });
                foreach (var titem in item.Element("translations").Elements("ru"))
                {
                    words.Last().Translates.Add(titem.Value);
                }
            }
        }

        private void fruitsAndVegetables100WordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            words.Clear();
            var doc = XDocument.Load("Data\\fruits_and_vegetables_100_word.xml");
            foreach (var item in doc.Descendants("item"))
            {
                var word = item.Element("en").Value;
                words.Add(new Word() { Name = word });
                foreach (var titem in item.Elements("ru"))
                {
                    words.Last().Translates.Add(titem.Value);
                }
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton4_Click_1(object sender, EventArgs e)
        {
            reactionsTime.Clear();
            stat = new Dictionary<Word, WordStat>();
            bestStreak = 0;
        }

        private void cookingVocabulary100ЦщквыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = XDocument.Load("Data\\cooking_vocabulary_ru_en.xml");
            LoadDataset(doc, true);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            listView1.Visible = !listView1.Visible;
        }

        private void invertedCollocations100CollocationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = XDocument.Load("Data\\rus_eng_inverted_collocations.xml");
            LoadDataset(doc, true);
        }
    }
}
