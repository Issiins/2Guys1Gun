namespace Entity
{
    public interface IHealth
    {
        void TakeDamage(float damage);
        void Heal(float amount);
        void Kill();
    }
}