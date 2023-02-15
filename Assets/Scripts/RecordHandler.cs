using Frontend;
using Helper;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace RecordIO
{
    public class RecordHandler : MonoBehaviour
    {
        // Number of frames per second
        public int FrameRate { get { return 30; } }

        private List<RenderDatum> data;
        private int curr_frame = -1;
        public int CurrFrame { get { print(curr_frame); return curr_frame; } set { print(value);  curr_frame = value; } }
        private GameController gameController;
        private FrontendController frontendController;
        private Thread playFrames;
        private bool paused;
        private bool framePending = false;
        private bool propsPending = false;
        private List<Models.Prop> props;

        // Start is called before the first frame update
        void Start()
        {
            data = new List<RenderDatum>();
            gameController = GetComponent<GameController>();
            frontendController = GetComponent<FrontendController>();
            playFrames = new Thread(new ThreadStart(RenderUntilExhausted));
        }

        /// <summary>
        /// The "pause" button.
        /// </summary>
        public void Pause()
        {
            paused = true;
        }
        
        /// <summary>
        /// The "resume" button
        /// </summary>
        public void Resume()
        {
            paused = false;
            playFrames.Interrupt();
        }

        /// <summary>
        /// The "stop" button: note that frame index reset to zero.
        /// </summary>
        public void Stop()
        {
            paused = false;
            playFrames.Abort();
            CurrFrame = -1;
        }

        /// <summary>
        /// Syntatic sugar for the list of JSON string of RenderData.
        /// </summary>
        /// <param name="jsonList"> the JSON string </param>
        /// <param name="playAll"> Refer to the overloaded function.</param>
        public void LoadArray(string jsonList, bool playAll = false)
        {
            LoadArray(Utilities.Deserialize<List<ReplayEntry>>(jsonList), playAll);
        }

        /// <summary>
        /// Load a set of frames to the player.
        /// </summary>
        /// <param name="renderData"> The list of frames </param>
        /// <param name="playAll"> Play all frames if true, otherwise render the first frame.</param>
        public void LoadArray(List<ReplayEntry> renderData, bool playAll = false)
        {
            data.Clear();
            foreach (var renderDatum in renderData)
            {
                AddFrame(renderDatum.round_state);
            }
            if(!playAll)
            {
                //RenderFrameAt(0);
            } else
            {
                RenderFrames(0, data.Count);
            }
        }
        /// <summary>
        /// Load a frame to the game scene.
        /// </summary>
        /// <param name="datum"></param>
        public void Load(RenderDatum datum)
        {
            /* Backend bugs mitigations. */
            datum.message = datum.messgae;
            AddFrame(datum);
            RenderLatestFrame();
        }

        private void AddFrame(RenderDatum renderDatum)
        {
            if(data.Count > 0)
            {
                var last_frame = data[data.Count - 1];
                foreach (var ant in last_frame.ants)
                {
                    if(ant.hp > 0 && renderDatum.ants
                        .Where(o=>o.id == ant.id)
                        .ToList()
                        .Count == 0)
                    {
                        renderDatum.ants.Add(ant);
                    }
                }
                foreach (var tower in last_frame.towers)
                {
                    if(tower.Type != Models.Building.Behavior.Demolish &&
                        renderDatum.towers
                        .Where(o=>o.id == tower.id)
                        .ToList()
                        .Count == 0)
                    {
                        tower.Type = Models.Building.Behavior.Nil;
                        renderDatum.towers.Add(tower);
                    }
                }
                foreach (var barrack in last_frame.barracks)
                {
                    if (barrack.Type != Models.Building.Behavior.Demolish &&
                        renderDatum.towers
                        .Where(o => o.id == barrack.id)
                        .ToList()
                        .Count == 0)
                    {
                        barrack.Type = Models.Building.Behavior.Nil;
                        renderDatum.towers.Add(barrack);
                    }
                }
            }
            renderDatum.ants = renderDatum.ants
                .OrderBy(ant => ant.id)
                .ToList();
            renderDatum.ants.ForEach(ant=> ant.id = (ant.id % 2 == 0)? ant.id / 2 : ant.id);
            renderDatum.barracks = renderDatum.barracks
                .OrderBy(camp => camp.id)
                .ToList();
            renderDatum.towers = renderDatum.towers
                .OrderBy(tower => tower.id)
                .ToList();
            renderDatum.attacks = renderDatum.attacks
                .OrderBy(bullet => bullet.id)
                .ToList();
            data.Add(renderDatum);
        }

        /// <summary>
        /// Output JSON string of the array of the whole game record.
        /// </summary>
        /// <returns></returns>
        public string DumpRecord()
        {
            return Utilities.Serialize(data);
        }

        /// <summary>
        /// Output number of frames to frontend.
        /// </summary>
        public void DumpSize()
        {
            frontendController.DumpFrameCount(data.Count);
        }

        /// <summary>
        /// Display a particular frame.
        /// </summary>
        /// <param name="index">Rank of a frame, starting from zero.</param>
        public void RenderFrameAt(int index)
        {
            if(!AssertValidIndex(index)) return;
            CurrFrame = index;
            framePending = true;
        }

        /// <summary>
        /// The "<<" button
        /// </summary>
        public void RenderPrevFrame()
        {
            RenderFrameAt(CurrFrame - 1);
        }

        /// <summary>
        /// The ">>" button
        /// </summary>
        public void RenderNextFrame()
        {
            RenderFrameAt(CurrFrame + 1);
        }

        /// <summary>
        /// Jump to the last frame, usually player mode or spectular mode.
        /// </summary>
        public void RenderLatestFrame()
        {
            RenderFrameAt(data.Count - 1);
        }

        /// <summary>
        /// Schedule to render a series of frames.
        /// </summary>
        /// <param name="startIndex">Rank of the start frame, starting from zero. </param>
        /// <param name="count">Number of frames to be rendered.</param>
        public async void RenderFrames(int startIndex, int count)
        {
            for(int it = startIndex; it < startIndex + count; it++)
            {
                RenderFrameAt(it);
                await Task.Delay(1000 / FrameRate);
            }
        }

        /// <summary>
        /// Continuously playing a series of frames.
        /// </summary>
        private async void RenderUntilExhausted()
        {
            while(CurrFrame < data.Count)
            {
                RenderNextFrame();
                if (paused) Thread.Sleep(Timeout.Infinite);
                await Task.Delay(1000 / FrameRate);
            }
        }

        /// <summary>
        /// Helper function for validating rank.
        /// </summary>
        /// <param name="index"> rank of frame </param>
        /// <returns>true if valid.</returns>
        private bool AssertValidIndex(int index)
        {
            if (!(-1 <= index && index < data.Count))
            {
                print(index);
                Debug.LogError("Please check if frame number is valid");
                return false;
            }
            return true;
        }

        public void LoadProps(List<Models.Prop> __props)
        {
            if(props != null)
            {
                Debug.LogError("Props list is not null, so no additions needed");
                return;
            }
            props = __props;
            propsPending = true;
        }

        /// <summary>
        /// 
        /// </summary>
        private void Update()
        {
            if(framePending)
            {
                framePending = false;
                if(CurrFrame == -1)
                {
                    gameController.ClearScene();
                } else
                {
                    gameController.LoadFrame(data[CurrFrame]);
                }
                frontendController.DumpCurrFrame(CurrFrame);
            }
            if(propsPending)
            {
                gameController.LoadProps(props);
                propsPending = false;
            }
        }
    }
}

