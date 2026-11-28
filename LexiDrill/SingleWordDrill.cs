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

            };
            rec.NewSegment = (seg) =>
            {
                var data = rec.vadAccumBytes.ToArray();
                lock (decodeQueue)
                    decodeQueue.Enqueue((data, rec.WaveFormat, seg.Duration(rec.WaveFormat.SampleRate)));
            };
        }
        Queue<(byte[], WaveFormat, TimeSpan)> decodeQueue = new();

        public class Word
        {
            public string Name;
            public List<string> Translates = new List<string>();
        }

        List<Word> words = new List<Word>();
        private void toolStripButton1_Click(object sender, EventArgs e)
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
        //make lru cache
        Dictionary<Word, int> stat = new Dictionary<Word, int>();
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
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

            rec.StartRecording();
        }

        private Word GetWord()
        {
            var max = 0;
            if (stat.Any())
                max = stat.Max(z => z.Value);

            var r = words[rand.Next(words.Count)];
            if (!stat.ContainsKey(r))
            {
                stat.Add(r, 1);
            }
            else
                stat[r]++;

            label1.Text = r.Translates[0];
            return r;
        }

        Word currentWord;
        private async void timer1_Tick(object sender, EventArgs e)
        {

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
                var res = await DecodeRawWav(deq.Item1, rec.WaveFormat);
                var lvi = new ListViewItem([currentWord.Name.ToLower().Trim(), res.ToLower().Trim(), string.Join(", ", currentWord.Translates)]);
                if (currentWord.Name.ToLower().Trim() == res.ToLower().Trim())
                {
                    scores++;
                    lvi.BackColor = Color.LightGreen;
                }
                else
                {
                    lvi.BackColor = Color.Pink;
                }

                listView1.Items.Insert(0, lvi);
                currentWord = GetWord();

                totalAsked++;
                var perc = scores / (double)totalAsked;
                label2.Text = "Scores: " + scores + " / " + totalAsked + " (" + Math.Round(perc * 100.0, 2) + "%)";
            }
        }
        int scores = 0;
        int totalAsked = 0;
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

    }
}
