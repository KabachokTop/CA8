using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var computer = new ComputerFacade();

Console.WriteLine("===== УВІМКНЕННЯ КОМП'ЮТЕРА =====");
computer.BeginWork();

Console.WriteLine();
Console.WriteLine("===== ВИМКНЕННЯ КОМП'ЮТЕРА =====");
computer.StopWork();

public abstract class Device
{
    private static readonly Random Rnd = new();
    private readonly string _name;

    protected Device(string name) => _name = name;

    protected void Report(string action)
    {
        bool ok = Rnd.Next(100) < 85;
        Console.WriteLine(ok
            ? $"[{_name}] {action}: виконано"
            : $"[{_name}] {action}: виконано із попередженням");
    }
}

public class PowerSupply : Device
{
    public PowerSupply() : base("Блок живлення") { }

    public void SupplyPower() => Report("подати живлення");
    public void PowerVideoCard() => Report("подати живлення на відеокарту");
    public void PowerMemory() => Report("подати живлення на оперативну пам'ять");
    public void PowerOpticalDrive() => Report("подати живлення на пристрій для читання дисків");
    public void PowerHardDrive() => Report("подати живлення на вінчестер");

    public void CutVideoCard() => Report("припинити живлення відеокарти");
    public void CutMemory() => Report("припинити живлення оперативної пам'яті");
    public void CutOpticalDrive() => Report("припинити живлення пристрою для читання дисків");
    public void CutHardDrive() => Report("припинити живлення вінчестера");
    public void PowerOff() => Report("вимкнення");
}

public class Sensors : Device
{
    public Sensors() : base("Датчики") { }

    public void CheckVoltage() => Report("перевірити напругу");
    public void CheckPowerSupplyTemperature() => Report("перевірити температуру у блоці живлення");
    public void CheckVideoCardTemperature() => Report("перевірити температуру відеокарти");
    public void CheckMemoryTemperature() => Report("перевірити температуру оперативної пам'яті");
    public void CheckAllTemperatures() => Report("перевірити температуру всіх систем");
}

public class VideoCard : Device
{
    public VideoCard() : base("Відеокарта") { }

    public void Start() => Report("запуск");
    public void CheckMonitorConnection() => Report("перевірка зв'язку з монітором");
    public void ShowMemoryInfo() => Report("виведення даних про оперативну пам'ять");
    public void ShowOpticalDriveInfo() => Report("виведення інформації про пристрій для читання дисків");
    public void ShowHardDriveInfo() => Report("виведення даних про вінчестер");
    public void ShowGoodbye() => Report("виведення на монітор прощального повідомлення");
}

public class Memory : Device
{
    public Memory() : base("Оперативна пам'ять") { }

    public void StartDevices() => Report("пуск пристроїв");
    public void Analyze() => Report("аналіз пам'яті");
    public void Clear() => Report("чищення пам'яті");
}

public class HardDrive : Device
{
    public HardDrive() : base("Вінчестер") { }

    public void Start() => Report("запуск");
    public void CheckBootSector() => Report("перевірка завантажувального сектора");
    public void Stop() => Report("зупинка пристрою");
}

public class OpticalDrive : Device
{
    public OpticalDrive() : base("Оптичний привід") { }

    public void Start() => Report("запуск");
    public void CheckDisc() => Report("перевірка наявності диска");
    public void ReturnToHome() => Report("повернення у вихідну позицію");
}

public class ComputerFacade
{
    private readonly PowerSupply _power = new();
    private readonly Sensors _sensors = new();
    private readonly VideoCard _video = new();
    private readonly Memory _memory = new();
    private readonly HardDrive _hdd = new();
    private readonly OpticalDrive _optical = new();

    public void BeginWork()
    {
        _power.SupplyPower();                      
        _sensors.CheckVoltage();                   
        _sensors.CheckPowerSupplyTemperature();    
        _sensors.CheckVideoCardTemperature();      
        _power.PowerVideoCard();                    
        _video.Start();
        _video.CheckMonitorConnection();           
        _sensors.CheckMemoryTemperature();         
        _power.PowerMemory();                     
        _memory.StartDevices();                    
        _memory.Analyze();                          
        _video.ShowMemoryInfo();                   
        _power.PowerOpticalDrive();                 
        _optical.Start();                           
        _optical.CheckDisc();                      
        _video.ShowOpticalDriveInfo();              
        _power.PowerHardDrive();                    
        _hdd.Start();                              
        _hdd.CheckBootSector();                    
        _video.ShowHardDriveInfo();                
        _sensors.CheckAllTemperatures();            
    }

    public void StopWork()
    {
        _hdd.Stop();                                
        _memory.Clear();                           
        _memory.Analyze();                       
        _video.ShowGoodbye();                    
        _optical.ReturnToHome();                 
        _power.CutVideoCard();                    
        _power.CutMemory();                        
        _power.CutOpticalDrive();                
        _power.CutHardDrive();                    
        _sensors.CheckVoltage();                   
        _power.PowerOff();              
    }
}