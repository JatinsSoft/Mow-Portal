namespace MealsOnWheels.SPA.CommonHelper
{
    public class StateContainer<T>
    {
        public T Value { get; set; } = default(T)!;
        public event Action OnStateChange = null!;
        public void SetValue(T value)
        {
            this.Value = value;
            //NotifyStateChanged();//Verify this is needed or not
        }

        // Method to clear the state
        public void ClearValue()
        {
            Value = default(T)!;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChange?.Invoke();
    }
}