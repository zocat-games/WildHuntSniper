namespace Zocat
{
    public class MessagePanel : UIPanel
    {
        #region Initialize

        // public  void Initialize(GameManager _GameManager)
        // {
        //     base.Initialize(_GameManager);
        //     TopMessage.Initialize(_GameManager);
        // }

        public void ShowPanel()
        {
            base.Show();
        }

        public override void Hide()
        {
            base.Hide();
        }

        #endregion

        /*--------------------------------------------------------------------------------------*/

        // public TopMessage TopMessage;
        //
        // public void ShowMessage(UIPanel _CurrentPanel, string _Message)
        // {
        //     if (_CurrentPanel.GetType() == typeof(TopMessage))
        //     {
        //         _CurrentPanel.Show();
        //         ((TopMessage)_CurrentPanel).ShowMessage(_Message);
        //     }
        // }
    }
}