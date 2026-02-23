namespace Entity
{
    public interface IHealthManager : IHealth
    {
        void UpdateMaxHealth(float health);
    }
}