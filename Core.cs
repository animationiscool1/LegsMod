using MelonLoader;
using UnityEngine;
using System.Collections;

[assembly: MelonInfo(typeof(LegsMod.Core), "LegsMod", "1.0.0", "AnAnimator", null)]
[assembly: MelonGame("XORWIRE Games", "Chemp Physics")]

namespace LegsMod
{
    public class Core : MelonMod
    {
        private const string ParentPath = "TerminalStuff/Terminal/Panel/Tabs/Settings/Tabs/General";
        private const float YOffset = -0.34f;

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            MelonCoroutines.Start(SetupLegs());
        }

        private IEnumerator SetupLegs()
        {
            // Retry for a few seconds in case objects spawn slightly after the scene loads
            for (int i = 0; i < 10; i++)
            {
                GameObject root = GameObject.Find("NewStuff");
                if (root != null)
                {
                    Transform general = root.transform.Find(ParentPath);
                    Transform legs = general != null ? general.Find("LEGS") : null;
                    Transform directorsMode = general != null ? general.Find("DirectorsMode") : null;

                    if (legs != null && directorsMode != null)
                    {
                        legs.gameObject.SetActive(true);
                        legs.position = directorsMode.position + new Vector3(0f, YOffset, 0f);
                        LoggerInstance.Msg("LEGS activated and moved to DirectorsMode.");
                        yield break;
                    }
                }
                yield return new WaitForSeconds(0.5f);
            }

            LoggerInstance.Warning("Could not find LEGS or DirectorsMode.");
        }
    }
}
