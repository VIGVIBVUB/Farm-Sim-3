using UnityEngine;

public enum FoodType
{
    Hay, 
    Grain,
    Vegetable,
    RottenFood, 
    AnimalFood
}

public class GameManager : MonoBehaviour
{
    public Chicken chicken;
    public Cow cow;
    public Pig pig;

    public Animal[] animals; 

    void Start()
    {
        Debug.Log("=== Welcome to Happy Farm ===");

        foreach (var a in animals)
        {
            if (a == null) continue;
            a.Init(a.gameObject.name);
            a.GetStatus();
        }

        if (animals.Length > 0) animals[0].Feed(5);
        if (animals.Length > 1) animals[1].Feed(animals[1].PreferredFood, 10);
        if (animals.Length > 2) animals[2].Feed(FoodType.RottenFood, 5);

        foreach (var a in animals)
        {
            if (a == null) continue;
            a.Produce();
            a.GetStatus();
        }
    }
}

public abstract class Animal : MonoBehaviour
{
    public string Name;
    public int Hunger;
    public int Happiness;

    public FoodType PreferredFood;

    public virtual void Init(string name)
    {
        Name = name;
        Hunger = 50;
        Happiness = 50;
    }

    protected void AdjustHunger(int delta) => Hunger = Mathf.Clamp(Hunger - delta, 0, 100);
    protected void AdjustHappiness(int delta) => Happiness = Mathf.Clamp(Happiness + delta, 0, 100);

    public virtual void Feed(int amount)
    {
        AdjustHunger(amount);
        AdjustHappiness(amount / 2);
        Debug.Log($"{Name} ate generic food. Hunger={Hunger}, Happiness={Happiness}");
    }

    public virtual void Feed(FoodType food, int amount)
    {
        if (food == FoodType.RottenFood)
        {
            AdjustHappiness(-20);
            Debug.Log($"{Name} ate rotten food. Happiness={Happiness}");
        }
        else if (food == FoodType.AnimalFood)
        {
            Feed(amount);
        }
        else if (food == PreferredFood)
        {
            AdjustHunger(amount);
            AdjustHappiness(15);
            Debug.Log($"{Name} ate preferred food {food}. Happiness={Happiness}");
        }
        else
        {
            Feed(amount);
            Debug.Log($"{Name} ate {food} (not preferred).");
        }
    }

    public virtual void GetStatus()
    {
        Debug.Log($"{Name} -> Hunger:{Hunger}, Happiness:{Happiness}, Preferred:{PreferredFood}");
    }

    public abstract void MakeSound();
    public abstract void Produce();
}



