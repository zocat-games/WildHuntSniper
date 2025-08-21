using EventHandler = Opsive.Shared.Events.EventHandler;


namespace Zocat
{
    public class CurrencyManager : MonoSingleton<CurrencyManager>
    {
        protected override void Awake()
        {
            base.Awake();
            EventHandler.RegisterEvent(EventManager.AfterCreateMap, AfterCreateMap);
        }

        private void AfterCreateMap()
        {
            // if (MapManager.CurrentMap.NewlyCreated) MoneyAmount = ConfigManager.InitialMoney;
            EventHandler.ExecuteEvent(EventManager.MoneyAmountChanged);
        }

        /*--------------------------------------------------------------------------------------*/

        public void AddMoney(int amount)
        {
            MoneyAmount += amount;
        }

        public void RemoveMoney(int amount, bool animate = false)
        {
            MoneyAmount -= amount;
        }

        private int money;

        private void OnEnable()
        {
            // money = ES3.Load("Money", ConfigManager.InitialMoney);
        }

        private void OnApplicationPause(bool pause)
        {
            // ES3.Save("Money", money);
        }


        public int MoneyAmount
        {
            get => money;
            private set
            {
                money = value;
                EventHandler.ExecuteEvent(EventManager.MoneyAmountChanged);
            }
        }

        public bool MoneyEnough(int coming) => MoneyAmount >= coming;
    }

    public enum CurrencyType
    {
        Money,
        Diamond
    }
}