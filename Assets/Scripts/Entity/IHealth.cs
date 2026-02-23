namespace Entity
{
    public interface IHealth
    {
        void TakeDamage(float damage);
        bool IsAlive();
        void Heal(float amount);
        void Kill();
    }
}