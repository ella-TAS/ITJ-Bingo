namespace Celeste.Mod.ITJBingo;

class OuiFileSelectSlotProgressionPicker : OuiFileSelectSlot.Button {
    private ProgressionType _progression;
    public ProgressionType Progression {
        get => _progression;
        set {
            _progression = value;
            Label = $"Progression: {value}";
        }
    }

    private readonly OuiFileSelectSlot selectSlot;

    public OuiFileSelectSlotProgressionPicker(OuiFileSelectSlot selectSlot) {
        this.selectSlot = selectSlot;

        Progression = ITJBingoModule.Settings.DefaultProgression;
        Scale = 0.5f;
        Action = () => changeProgression(1);
    }

    private void changeProgression(int direction) {
        Audio.Play((direction > 0) ? "event:/ui/main/button_toggle_on" : "event:/ui/main/button_toggle_off");

        int values = Enum.GetValues<ProgressionType>().Length;
        Progression = (ProgressionType) (((int) Progression + direction + values) % values);

        selectSlot.WiggleMenu();
    }
}
