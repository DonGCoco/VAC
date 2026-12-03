# VAC Demo Day

1. Open the project in Unity `6000.2.15f1` and switch the active build profile to Android.
2. Select **VAC → Build Demo Day APK**. Unity writes `Builds/VAC-Demo-Day.apk` with the application ID `com.vacexperiment.demoday`.
3. Install the APK on Magic Leap 2 using Magic Leap Hub or `adb install -r Builds/VAC-Demo-Day.apk`. Launch **VAC Demo Day** from the headset.

Use the controller **Menu** button to start. Press the left or right side of the trackpad to move, use the trigger to rotate, and press the bumper to drop. The existing countdown precedes gameplay. At roughly 30 seconds, the board moves from 0.8 m to 2.0 m after the current piece locks. The score and stack carry over. The board and its text scale with distance, preserving their approximate apparent size from the starting position. A complete round takes about a minute of play.

When **Did anything change?** appears, let the player answer, then press **Menu** to reveal the distances. Press **Menu** again to return to the welcome screen for the next player. For the live explanation, point out that the board moved while the headset's optical focus distance stayed fixed. The study examines whether changing that mismatch affects visual comfort, depth judgments, or task performance.
