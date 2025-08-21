using TMPro;

namespace Zocat
{
    public class WinPanel : UIPanel
    {
        public TextMeshProUGUI LevelTmp;
        public CustomButton GoBtn;

        public override void Initialize()
        {
            base.Initialize();
            GoBtn.InitializeClick(StreamingManager.Decide);
        }

        public override void Show()
        {
            base.Show();

            LevelTmp.text = $"{LevelIndexManager.CurrentIndexPlus}. Level";
            AudioManager.PlaySfx(SfxEnum.collect_item_16);
        }
    }
}