using MagicLeap.Examples;
using UnityEngine;
using UnityEngine.InputSystem;
using VACExperiment.Tetris;

namespace VACExperiment
{
    public class VACDemoDay : MonoBehaviour
    {
        private const float NearDepthMeters = 0.8f;
        private const float FarDepthMeters = 2f;
        private const float SecondsPerDepth = 30f;

        [SerializeField] private TetrisManager tetris;
        [SerializeField] private ApparentSizeController apparentSize;

        private enum Screen { Ready, Playing, Question, Reveal }

        private MagicLeapController controller;
        private Transform viewer;
        private GameObject panel;
        private TextMesh title;
        private TextMesh instructions;
        private Screen screen;
        private Vector3 roundOrigin;
        private Vector3 roundForward;

        private void Start()
        {
            viewer = Camera.main.transform;
            panel = new GameObject("Demo Day prompts");
            panel.transform.SetParent(viewer, false);
            panel.transform.localPosition = new Vector3(0f, 0f, 0.75f);
            title = CreateLabel("Title", 0.065f, 0.007f);
            instructions = CreateLabel("Instructions", -0.035f, 0.0045f);

            controller = MagicLeapController.Instance;
            controller.MenuPressed += HandleMenu;
            tetris.onSessionCompleted.AddListener(FinishRound);
            ShowReady();
        }

        private void OnDestroy()
        {
            if (controller != null)
                controller.MenuPressed -= HandleMenu;
            if (tetris != null)
                tetris.onSessionCompleted.RemoveListener(FinishRound);
            if (panel != null)
                Destroy(panel);
        }

        private TextMesh CreateLabel(string labelName, float y, float characterSize)
        {
            GameObject label = new(labelName);
            label.transform.SetParent(panel.transform, false);
            label.transform.localPosition = new Vector3(0f, y, 0f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 48;
            text.characterSize = characterSize;
            return text;
        }

        private void HandleMenu(InputAction.CallbackContext context)
        {
            switch (screen)
            {
                case Screen.Ready:
                    StartRound();
                    break;
                case Screen.Question:
                    ShowScreen(Screen.Reveal, "The board moved",
                        "0.8 m to 2.0 m\nSimilar apparent size\nSame headset focus distance\n\nMenu: next player");
                    break;
                case Screen.Reveal:
                    ShowReady();
                    break;
            }
        }

        private void ShowReady()
        {
            tetris.SetVisualsVisible(false);
            ShowScreen(Screen.Ready, "AR Block Challenge",
                "Trackpad: move left or right\nTrigger: rotate\nBumper: drop\n\nMenu: start");
        }

        private void StartRound()
        {
            roundOrigin = viewer.position;
            roundForward = Vector3.ProjectOnPlane(viewer.forward, Vector3.up).normalized;
            if (roundForward.sqrMagnitude < 0.001f)
                roundForward = Vector3.Cross(viewer.right, Vector3.up).normalized;

            transform.rotation = Quaternion.LookRotation(roundForward, Vector3.up);
            PlaceBoardAt(NearDepthMeters);
            screen = Screen.Playing;
            panel.SetActive(false);
            tetris.BeginDemoSession(SecondsPerDepth, () => PlaceBoardAt(FarDepthMeters));
        }

        private void PlaceBoardAt(float depthMeters)
        {
            transform.position = roundOrigin + roundForward * depthMeters;
            apparentSize.ApplyForDistance(depthMeters);
        }

        private void FinishRound()
        {
            tetris.SetVisualsVisible(false);
            ShowScreen(Screen.Question, "Did anything change?",
                $"Lines cleared: {tetris.LinesCleared}    Score: {tetris.Score}\n\nMenu: reveal");
        }

        private void ShowScreen(Screen next, string heading, string body)
        {
            screen = next;
            title.text = heading;
            instructions.text = body;
            panel.SetActive(true);
        }
    }
}
