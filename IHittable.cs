using Godot;

public interface IHittable
{
    void TakeHit(int damage, Vector2 knockback);

}