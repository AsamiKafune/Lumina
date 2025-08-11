using MelonLoader;
using UnityEngine;

namespace core
{
    public class Lumina : MelonMod
    {

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }

        public override void OnLateUpdate()
        {
            Application.targetFrameRate = 9999;

            GameObject resultBG = GameObject.Find("GameBG1");
            if (resultBG != null)
            {
                Transform rawImage = resultBG.transform.Find("RawImage");
                if (rawImage != null)
                {
                    rawImage.gameObject.SetActive(false);
                }
            }

            Transform player = null;

            GameObject roleroot = GameObject.Find("RoleRoot");
            if (roleroot != null)
            {

                foreach (Transform child in roleroot.transform)
                {
                    if (child.name == "RoleRoom")
                    {
                        Transform audioListener = child.Find("AudioListener");
                        if (audioListener != null)
                        {
                            player = child.transform;
                        }
                    }
                }
            }

            if (player != null) {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    player.position += Vector3.up * 1f;
                }
            }
        }
    }
}
