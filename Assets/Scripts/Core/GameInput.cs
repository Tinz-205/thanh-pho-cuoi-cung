using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Nơi duy nhất khai báo phím điều khiển (Input System). Mọi script khác chỉ đọc từ đây,
/// nên muốn đổi phím chỉ cần sửa một chỗ.
/// </summary>
public static class GameInput {
    public static InputAction Move { get; private set; }
    public static InputAction Jump { get; private set; }
    public static InputAction Drop { get; private set; }
    public static InputAction Attack { get; private set; }
    public static InputAction Ranged { get; private set; }
    public static InputAction Special { get; private set; }
    public static InputAction HealthPotion { get; private set; }
    public static InputAction ManaPotion { get; private set; }
    public static InputAction Pause { get; private set; }
    public static InputAction Advance { get; private set; }

    private static InputActionMap map;

    // Chạy lại mỗi lần vào Play Mode, kể cả khi tắt Domain Reload (mặc định của các bản Unity mới).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init() {
        map?.Dispose();
        map = new InputActionMap("Gameplay");

        Move = map.AddAction("Move", InputActionType.Value);
        Move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        Move.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/leftArrow").With("Positive", "<Keyboard>/rightArrow");
        Move.AddCompositeBinding("1DAxis").With("Negative", "<Gamepad>/dpad/left").With("Positive", "<Gamepad>/dpad/right");
        Move.AddBinding("<Gamepad>/leftStick/x");

        Jump = Button("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth");
        Drop = Button("Drop", "<Keyboard>/s", "<Keyboard>/downArrow", "<Gamepad>/dpad/down");
        Attack = Button("Attack", "<Keyboard>/j", "<Gamepad>/buttonWest");
        Ranged = Button("Ranged", "<Keyboard>/k", "<Gamepad>/buttonNorth");
        Special = Button("Special", "<Keyboard>/l", "<Gamepad>/buttonEast");
        HealthPotion = Button("HealthPotion", "<Keyboard>/1", "<Gamepad>/leftShoulder");
        ManaPotion = Button("ManaPotion", "<Keyboard>/2", "<Gamepad>/rightShoulder");
        Pause = Button("Pause", "<Keyboard>/escape", "<Gamepad>/start");
        Advance = Button("Advance", "<Keyboard>/space", "<Keyboard>/enter", "<Mouse>/leftButton", "<Gamepad>/buttonSouth");

        map.Enable();
    }

    private static InputAction Button(string name, params string[] bindings) {
        InputAction action = map.AddAction(name, InputActionType.Button);
        foreach (string binding in bindings) action.AddBinding(binding);
        return action;
    }
}
