using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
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
            richTextBox1.GotFocus += RichTextBox1_GotFocus;
        }

        private void RichTextBox1_GotFocus(object? sender, EventArgs e)
        {
            HideCaret(richTextBox1.Handle);
        }

        [DllImport("user32.dll")]
        static extern bool HideCaret(IntPtr hWnd);


        private void LoadHomophones()
        {
            var doc = XDocument.Load("Data\\homophones.xml");
            AppendHomophones(doc);
        }

        private void LoadMinimalPairHomophones()
        {
            var doc = XDocument.Load("Data\\minimal_pair_homophones.xml");
            AppendHomophones(doc);
        }

        public void AppendHomophones(XDocument doc)
        {
            foreach (var item in doc.Descendants("pair"))
            {
                var words = item.Elements("word").Select(z => z.Value).ToArray();
                HomophonesGroup group = null;
                foreach (var witem in words)
                {
                    group = homophonesGroups.FirstOrDefault(z => z.Homophones.Contains(witem));
                    if (group != null)
                        break;
                }

                if (group == null)
                {
                    group = new HomophonesGroup();
                    homophonesGroups.Add(group);
                }

                foreach (var witem in words)
                {
                    if (!group.Homophones.Contains(witem))
                        group.Homophones.Add(witem);

                    if (!homophones.ContainsKey(witem))
                        homophones.Add(witem, group);
                }
            }
        }

        public class HomophonesGroup
        {
            public List<string> Homophones = new List<string>();
        }

        public List<HomophonesGroup> homophonesGroups = new List<HomophonesGroup>();
        public Dictionary<string, HomophonesGroup> homophones = new Dictionary<string, HomophonesGroup>();

        Queue<(byte[], WaveFormat, TimeSpan)> decodeQueue = new();
        TimeSpan reactionTime;
        TimeSpan startReactionTime;


        List<Word> words = new List<Word>();
        Word[] sessionWords;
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
            var reverse = d.AddBool("Reverse");

            if (!d.ShowDialog())
                return;

            langNode1 = node1.Value;
            langNode2 = node2.Value;
            if (reverse.Value)
                (langNode1, langNode2) = (langNode2, langNode1);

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
                words.Add(new Word() { Synonyms = [word] });
                foreach (var titem in item.Elements(langNode2))
                {
                    words.Last().Translates.Add(titem.Value);
                }
            }
            toolStripStatusLabel1.Text = $"Words: {words.Count}";
        }

        private void LoadDatasetWithCategories(XDocument doc, bool reversed = false)//autodetect
        {
            var nodeName = doc.Root.Descendants("category").Elements().First().Name.LocalName;
            var names = doc.Root.Descendants("category").Elements().First().Elements().Select(z => z.Name.LocalName).Distinct().ToArray();
            var langNode1 = names[0];
            var langNode2 = names[1];
            if (reversed)
                (langNode1, langNode2) = (langNode2, langNode1);

            words.Clear();

            foreach (var item in doc.Descendants(nodeName))
            {
                var word = item.Element(langNode1).Value;
                words.Add(new Word() { Synonyms = [word] });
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
                var w = new Word() { };
                words.Add(w);
                foreach (var titem in item.Elements(langNode1))
                {
                    w.Synonyms.Add(titem.Value);
                }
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
        int promptMode;
        int wordsLimit;
        int recognizeMode;
        T[] GetRandomElements<T>(T[] source, int count)
        {
            if (count < 0 || count > source.Length)
                throw new ArgumentOutOfRangeException(nameof(count));

            T[] copy = (T[])source.Clone();
            Random.Shared.Shuffle(copy);

            return copy[..count];
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            var d = AutoDialog.DialogHelpers.StartDialog();
            var newWordStrategyProp = d.AddOptions("Strategy", ["random", "last recently used", "Highest error rate word"], 0);
            var reactionTimeMeasureMode = d.AddOptions("Reaction time mode", ["start", "end"], 0);
            var recognizeModeProp = d.AddOptions("Recognize mode", ["simple", "filling gaps"], 0);
            var translatesModesProp = d.AddOptions("Prompt mode", ["random", "all"], 1);
            var wordsLimitProp = d.AddInt("Words limit ", words.Count, min: 1, max: words.Count);

            if (!d.ShowDialog())
                return;

            recognizeMode = recognizeModeProp.ValueIdx;
            newWordStrategy = (NewWordStrategyEnum)(newWordStrategyProp.ValueIdx);
            reactionTimeModeIdx = reactionTimeMeasureMode.ValueIdx;
            promptMode = translatesModesProp.ValueIdx;
            wordsLimit = wordsLimitProp.Value;
            sessionWords = GetRandomElements(words.ToArray(), wordsLimit);
            //init stat
            foreach (var item in words)
                if (!stat.ContainsKey(item))
                    stat.Add(item, new WordStat() { Showed = 0 });

            GetWordNoRepeats();

            if (Configs.RuntimeTranscribing)
            {
                if (model == null)
                    model = TranscribeCommand.LoadModel(Configs.GGUFPath);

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

            totalShowedLastSession = 0;
            rec.StartRecording();
        }

        private void GetWordNoRepeats()
        {
            while (true)
            {
                var _currentWord = GetWord();
                if (_currentWord != currentWord)
                {
                    currentWord = _currentWord;
                    break;
                }
            }

            //update stat
            if (!stat.ContainsKey(currentWord))
            {
                stat.Add(currentWord, new WordStat() { Showed = 1 });
            }
            else
                stat[currentWord].Showed++;
            totalShowedLastSession++;
            startTimestamp = DateTime.Now;
        }

        DateTime startTimestamp;
        DateTime sessionStartTimestamp;

        private Word GetWord()
        {

            var max = 0;
            if (stat.Any())
                max = stat.Max(z => z.Value.Showed);

            var r = sessionWords[rand.Next(sessionWords.Length)];

            if (newWordStrategy == NewWordStrategyEnum.HighestErrorRateWord)
            {
                if (stat.Any())
                {
                    var maxErrors = stat.Where(z => sessionWords.Contains(z.Key)).OrderByDescending(z => z.Value.Errors).First();
                    r = maxErrors.Key;
                }
            }
            else if (newWordStrategy == NewWordStrategyEnum.LRU)
            {
                var minw = stat.Min(z => totalShowedLastSession - z.Value.Showed);
                var wp = WeightedPicker.PickRandom(stat.Where(z => sessionWords.Contains(z.Key)).Select(z => (z.Key, (double)((totalShowedLastSession - z.Value.Showed) - minw + z.Value.Errors))).ToArray());
                r = wp;
            }



            if (promptMode == 1)
            {
                richTextBox1.Text = string.Join(",  ", r.Translates);
            }
            else
            {
                richTextBox1.Text = r.Translates[rand.Next(r.Translates.Count)];
            }

            return r;
        }
        int totalShowedLastSession = 0;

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

            if (!tr)
                return;

            string res = await DecodeRawWav(deq.Item1, rec.WaveFormat);
            res = res.ToLower().Trim();
            var puncts = res.Where(z => char.IsPunctuation(z)).ToArray();
            foreach (var item in puncts)
            {
                res = res.Replace(item + string.Empty, string.Empty);
            }

            var result = AreWordsEqual(currentWord, res);
            if (recognizeMode == 1)//fill gaps
            {
                result = CheckFillGapsAnswer(currentWord, richTextBox1.Text, res);
            }
            res = result.Item2;
            var localReactionTime = startReactionTime;
            if (reactionTimeModeIdx == 1)
                localReactionTime = reactionTime;

            reactionsTime.Add(localReactionTime.TotalSeconds);
            var cstat = stat[currentWord];
            var lvi = new ListViewItem([result.FinalWordName.ToLower().Trim(), res,
                    string.Join(", ", currentWord.Translates), $"{((int)localReactionTime.TotalSeconds)}s {localReactionTime.Milliseconds}ms",
              ""
            ]);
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
            lvi.SubItems[4].Text = $"{cstat.Showed - cstat.Errors} / {cstat.Showed} ({Math.Round(100.0 - 100.0 * (cstat.Errors / (double)cstat.Showed), 2)}%)";
            listView1.Items.Insert(0, lvi);

            GetWordNoRepeats();

            totalAsked++;
            var perc = scores / (double)totalAsked;
            label2.Text = "Scores: " + scores + " / " + totalAsked + " (" + Math.Round(perc * 100.0, 2) + "%)";
            var medianReaction = StatsExtensions.GetP50(reactionsTime);
            label3.Text = "Median reaction: " + Math.Round(medianReaction, 3) + "sec";
        }

        private (bool, string, string) CheckFillGapsAnswer(Word currentWord, string text, string res)
        {
            var ents = text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToArray();
            int gapInd = -1;
            for (int i = 0; i < ents.Length; i++)
            {
                if (ents[i].All(z => z == '_'))
                {
                    gapInd = i;
                    break;
                }
            }
            string restSent = "";
            for (int i = gapInd + 1; i < ents.Length; i++)
            {
                restSent += ents[i] + " ";
            }

            if (currentWord.Name != "-")
                restSent = currentWord.Name + " " + restSent;

            restSent = restSent.Replace("  ", " ");
            restSent = restSent.ToLower().Trim();

            if (restSent.StartsWith(res) && res.Trim().Length > 0)
                return (true, res, currentWord.Name);

            return (false, res, currentWord.Name);

        }

        private (bool IsCorrect, string Res, string FinalWordName) AreWordsEqual(Word word, string res)
        {
            var ret0 = AreWordsEqual(word.Name, res);
            if (ret0.Item1)
                return ret0;

            foreach (var item in word.Synonyms)
            {
                var ret = AreWordsEqual(item, res);
                if (ret.Item1)
                    return ret;
            }

            return ret0;
        }

        private (bool IsCorrect, string Res, string FinalWordName) AreWordsEqual(string word, string res)
        {
            var v = word.ToLower().Trim();

            var split1 = v.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var split2 = res.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            StringBuilder corrected = new StringBuilder();
            if (split1.Any(z => homophones.ContainsKey(z)))
            {
                //iterate all pairs
                if (split1.Length != split2.Length)
                    return (false, res, word);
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
                        return (false, res, word);

                    var group = homophones[w1];

                    if (!group.Homophones.Contains(w2))
                        return (false, res, word);

                    corrected.Append(w1);
                    corrected.Append(" ");
                }
                return (true, corrected.ToString().Trim(), word);
            }
            //todo check homophones here
            return (v == res, res, word);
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
                words.Add(new Word() { Synonyms = [word] });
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
                var w = new Word() { };
                foreach (var eitem in item.Elements("en"))
                {
                    w.Synonyms.Add(eitem.Value);
                }

                words.Add(w);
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
            foreach (var item in words)
            {
                stat.Add(item, new WordStat() { });
            }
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

        private void prepositionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = XDocument.Load("Data\\english_prepositions_200.xml");
            LoadDataset(doc, true);
        }

        private void articlesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var doc = XDocument.Load("Data\\english_articles_390.xml");
            LoadDatasetWithCategories(doc, true);
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            var d = AutoDialog.DialogHelpers.StartDialog();
            var fsProp = d.AddInt("Font size", richTextBox1.Font.Size);

            if (!d.ShowDialog())
                return;

            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, fsProp.Value);

        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            WordsListDialog w = new WordsListDialog();
            w.Init(words);
            w.ShowDialog();
            words = w.Words.ToList();
        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Xml files (*.xml)|*.xml";
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            var d = AutoDialog.DialogHelpers.StartDialog();
            var itemNodeName = d.AddString("Word node name", "word");

            var node1 = d.AddString("Language 1", "ru");
            var node2 = d.AddString("Language 2", "en");

            if (!d.ShowDialog())
                return;

            var langNode1 = node1.Value;
            var langNode2 = node2.Value;

            var root = new XElement("root");
            foreach (var item in words)
            {
                XElement word = new XElement(itemNodeName.Value);
                root.Add(word);

                foreach (var sitem in item.Synonyms)
                {
                    XElement engNod = new XElement(langNode1, sitem);
                    word.Add(engNod);
                }
                foreach (var titem in item.Translates)
                {
                    XElement trNod = new XElement(langNode2, titem);
                    word.Add(trNod);
                }

            }

            File.WriteAllText(sfd.FileName, root.ToString());

        }
    }
}
