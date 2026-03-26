using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Policy;

// 1. Интерфейсы для системы квестов

public interface IAcceptable
{
    void Accept();
    bool IsAccepted { get; }
}

public interface ITrackable
{
    int Progress { get; }
    int Target { get; }
    void UpdateProgress(int amount);
    bool IsCompleted { get; }
}

public interface IRewardable
{
    string Reward { get; }
    void GrantReward();
}

public interface ITimeLimited
{
    DateTime ExpirationDate { get; }
    bool IsExpired();
}

public interface IChainable
{
    IChainable NextQuest { get; set; }
    void SetNext(IChainable next);
    IChainable GetNext();
}

// 2. Абстрактный базовый класс для всех квестов

public abstract class Quest : IAcceptable, ITrackable, IRewardable
{
    public string Name { get; protected set; }
    public string Description { get; protected set; }
    protected bool accepted;
    protected int progress;
    protected int target;
    protected string reward;

    public Quest(string name, string description, int target, string reward)
    {
        Name = name;
        Description = description;
        this.target = target;
        this.reward = reward;
        progress = 0;
        accepted = false;
    }

    public virtual void Accept()
    {
        if (!accepted)
        {
            accepted = true;
            Console.WriteLine($"Квест \"{Name}\" принят.");
        }
        else
        {
            Console.WriteLine($"Квест \"{Name}\" уже принят.");
        }
    }

    public bool IsAccepted => accepted;

    public int Progress => progress;
    public int Target => target;
    public virtual void UpdateProgress(int amount)
    {
        if (!accepted) return;
        progress = Math.Min(progress + amount, target);
        Console.WriteLine($"Прогресс квеста \"{Name}\": {progress}/{target}");
        if (IsCompleted)
        {
            Console.WriteLine($"Квест \"{Name}\" выполнен!");
        }
    }
    public bool IsCompleted => accepted && progress >= target;

    public string Reward => reward;
    public virtual void GrantReward()
    {
        if (IsCompleted && !rewardGranted)
        {
            Console.WriteLine($"Вы получили награду: {reward}");
            rewardGranted = true;
        }
        else if (!IsCompleted)
        {
            Console.WriteLine($"Квест \"{Name}\" ещё не выполнен. Награда не выдана.");
        }
        else
        {
            Console.WriteLine($"Награда за квест \"{Name}\" уже была выдана.");
        }
    }
    private bool rewardGranted = false;
}

// 3. Конкретные классы квестов

public class MainQuest : Quest, IChainable
{
    public IChainable NextQuest { get; set; }

    public MainQuest(string name, string description, int target, string reward)
        : base(name, description, target, reward) { }

    public void SetNext(IChainable next)
    {
        NextQuest = next;
        Console.WriteLine($"Следующим квестом после \"{Name}\" установлен \"{(next as Quest)?.Name ?? "null"}\"");
    }

    public IChainable GetNext() => NextQuest;

    public override void GrantReward()
    {
        base.GrantReward();
        if (IsCompleted && NextQuest != null)
        {
            Console.WriteLine($"Открыт следующий квест: {(NextQuest as Quest)?.Name}");
        }
    }
}

public class SideQuest : Quest, IChainable
{
    public IChainable NextQuest { get; set; }

    public SideQuest(string name, string description, int target, string reward)
        : base(name, description, target, reward)
    { }

    public void SetNext(IChainable next) => NextQuest = next;
    public IChainable GetNext() => NextQuest;
}

public class DailyQuest : Quest, ITimeLimited
{
    public DateTime ExpirationDate { get; private set; }

    public DailyQuest(string name, string description, int target, string reward, DateTime expiration)
        : base(name, description, target, reward)
    {
        ExpirationDate = expiration;
    }

    public bool IsExpired() => DateTime.Now > ExpirationDate;

    public override void Accept()
    {
        if (IsExpired())
        {
            Console.WriteLine($"Нельзя принять просроченный квест \"{Name}\".");
            return;
        }
        base.Accept();
    }

    public override void UpdateProgress(int amount)
    {
        if (IsExpired())
        {
            Console.WriteLine($"Квест \"{Name}\" просрочен. Прогресс не обновляется.");
            return;
        }
        base.UpdateProgress(amount);
    }

    public override void GrantReward()
    {
        if (IsExpired())
        {
            Console.WriteLine($"Квест \"{Name}\" просрочен. Награда не выдаётся.");
            return;
        }
        base.GrantReward();
    }
}

public class EventQuest : Quest, ITimeLimited
{
    public DateTime ExpirationDate { get; private set; }
    public string EventName { get; private set; }

    public EventQuest(string eventName, string name, string description, int target, string reward, DateTime expiration)
        : base(name, description, target, reward)
    {
        EventName = eventName;
        ExpirationDate = expiration;
    }

    public bool IsExpired() => DateTime.Now > ExpirationDate;

    public override void Accept()
    {
        if (IsExpired())
        {
            Console.WriteLine($"Событие \"{EventName}\" завершено. Квест \"{Name}\" недоступен.");
            return;
        }
        base.Accept();
    }

    public override void GrantReward()
    {
        if (IsExpired())
        {
            Console.WriteLine($"Событие \"{EventName}\" завершено. Награда за квест \"{Name}\" не выдаётся.");
            return;
        }
        base.GrantReward();
    }
}

public class RepeatableQuest : Quest
{
    private int completionCount = 0;

    public RepeatableQuest(string name, string description, int target, string reward)
        : base(name, description, target, reward) { }

    public override void GrantReward()
    {
        if (IsCompleted)
        {
            completionCount++;
            Console.WriteLine($"Вы получили награду: {reward} (за {completionCount}-й раз)");
            progress = 0;
            
           
            Console.WriteLine($"Квест \"{Name}\" снова доступен для выполнения.");
        }
        else
        {
            base.GrantReward();
        }
    }
}

// 4. Демонстрация работы системы

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Система квестов ===\n");

        var mainQuest = new MainQuest("Спасение королевства", "Победить дракона", 3, "Меч героя");
        var sideQuest = new SideQuest("Помощь фермеру", "Собрать 10 яблок", 10, "Золотая монета");
        var dailyQuest = new DailyQuest("Охота на гоблинов", "Убить 5 гоблинов", 5, "Зелье здоровья", DateTime.Now.AddHours(2));
        var eventQuest = new EventQuest("Летний фестиваль", "Фейерверк", "Запустить 3 фейерверка", 3, "Призовой билет", DateTime.Now.AddDays(1));
        var repeatableQuest = new RepeatableQuest("Рыбная ловля", "Поймать 3 рыбы", 3, "Рыбный суп");

        mainQuest.SetNext(sideQuest);

        Console.WriteLine("--- Основной квест ---");
        mainQuest.Accept();
        mainQuest.UpdateProgress(1);
        mainQuest.UpdateProgress(2);
        mainQuest.GrantReward();  

        Console.WriteLine("\n--- Побочный квест ---");
        sideQuest.Accept();
        sideQuest.UpdateProgress(5);
        sideQuest.UpdateProgress(5);
        sideQuest.GrantReward();

        Console.WriteLine("\n--- Ежедневное задание ---");
        dailyQuest.Accept();
        dailyQuest.UpdateProgress(2);
        dailyQuest.UpdateProgress(3);
        dailyQuest.GrantReward();

        Console.WriteLine("\n--- Событийный квест ---");
        eventQuest.Accept();
        eventQuest.UpdateProgress(1);
        eventQuest.UpdateProgress(2);
        eventQuest.GrantReward();

        Console.WriteLine("\n--- Повторяемый квест ---");
        repeatableQuest.Accept();
        repeatableQuest.UpdateProgress(2);
        repeatableQuest.UpdateProgress(1); 
        repeatableQuest.GrantReward();     
        repeatableQuest.Accept();         
        repeatableQuest.UpdateProgress(2);
        repeatableQuest.UpdateProgress(1); 
        repeatableQuest.GrantReward();     

        Console.WriteLine("\n--- Полиморфизм: вывод всех квестов ---");
        List<Quest> quests = new List<Quest> { mainQuest, sideQuest, dailyQuest, eventQuest, repeatableQuest };
        foreach (var q in quests)
        {
            Console.WriteLine($"Квест: {q.Name}, Статус: {(q.IsCompleted ? "Выполнен" : "Не выполнен")}, Прогресс: {q.Progress}/{q.Target}");
        }

        Console.WriteLine("\n--- Проверка временных ограничений ---");
        Console.WriteLine($"Ежедневное задание просрочено? {(dailyQuest as ITimeLimited).IsExpired()}");
        Console.WriteLine($"Событийный квест просрочен? {(eventQuest as ITimeLimited).IsExpired()}");
    }
}




