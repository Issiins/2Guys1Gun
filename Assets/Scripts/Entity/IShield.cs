namespace Entity
{
    public interface IShield
    {
        float SetDuration(float amount);
        float GetShieldAmount();
        void RemoveShield(float amount);
    }
}