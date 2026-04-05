using System.Collections;

namespace TeklaApi2024;

public interface IParameters
{
    string Name { get; set; }
    string Material { get; set; }
    string Profile { get; set; }
    string Color { get; set; }
}

public interface IGirderParameters
{
    /// <summary>
    /// Параметры основных балок
    /// </summary>
    IParameters PrimaryBeam { get; set; }

    /// <summary>
    /// Параметры второстепенных балок
    /// </summary>
    IParameters SecondaryBeam { get; set; }

    /// <summary>
    /// Набор точек для построения системы
    /// </summary>
    ArrayList Points { get; set; }

    /// <summary>
    /// Ширина системы балок
    /// </summary>
    double Width { get; set; }

    /// <summary>
    /// Шаг системы балок
    /// </summary>
    double Step { get; set; }

    /// <summary>
    /// Номер соединения
    /// </summary>
    int ConnectionNumber { get; set; }
}