using UnityEngine;

// The inputs a mini-game can ask for. An enum is a fixed list of named options,
// and it shows up as a dropdown in the Inspector.
public enum InputType { Keyboard, Mouse, Both }

// Put this on the root of every mini-game prefab.
// It is only a settings card: it has no game logic of its own. The MiniGameManager
// reads these values to know what to show on screen and how long to play.
// Change the values in the Inspector, on your own prefab, not here in the code.
public class MiniGame : MonoBehaviour
{
    // The instruction word shown before the game starts. Keep it short!
    public string instruction = "Dodge!";
    // Tells the player which input to get ready
    public InputType input = InputType.Keyboard;
    // How many seconds the mini-game lasts
    public float duration = 5f;
    // true: surviving until time runs out is a win (Dodge!)
    // false: running out of time is a loss (Click!)
    public bool winOnTimeout = true;
}
