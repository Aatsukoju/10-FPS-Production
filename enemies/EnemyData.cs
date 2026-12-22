using Godot;

// Resource = дані без логіки (як POJO у Java, але Godot вміє зберігати його у .tres
// і показувати в Інспекторі). [GlobalClass] додає його в меню «Создать ресурс».
[GlobalClass]
public partial class EnemyData : Resource
{
	[ExportGroup("Основне")]
	[Export] public int MaxHealth { get; set; } = 3;
	[Export] public int ContactDamage { get; set; } = 1;
	[Export] public float MoveSpeed { get; set; } = 80f;

	[ExportGroup("Реакція на удар")]
	[Export] public float KnockbackForce { get; set; } = 400f;
	[Export] public float Friction { get; set; } = 1500f;
	[Export] public float FlashDuration { get; set; } = 0.1f;
	// Значення більші за 1 роблять спрайт яскравішим за норму.
	[Export] public Color HitFlashColor { get; set; } = new Color(3f, 3f, 3f);
	[Export] public Color BlockedFlashColor { get; set; } = new Color(0.5f, 0.5f, 1f);

	[ExportGroup("Стани")]
	// Індекс = номер стану. 1.0 = звичайна шкода, 0 = імунітет.
	// TODO: подумай, що робити, якщо масив коротший за StateCount
	[Export] public float[] DamageTakenByState { get; set; } = { 1f, 1f };
	// Скільки триває «здриг» при перемиканні стану (секунди).
	[Export] public float FlinchDuration { get; set; } = 0.15f;

	// TODO (пізніше): дроп, звуки, телеграф-час атаки...
}
