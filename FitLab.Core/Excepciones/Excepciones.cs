namespace FitLab.Core.Excepciones;

public class ID_no_encontrado_exception : Exception // hereda de la clase exception la cual es la clase por defecto de c# para las excepciones
{
    public ID_no_encontrado_exception(string mensaje) : base(mensaje){// Le pasara el mensaje a la clase padre
    }
}

public class Regla_negocio_exception : Exception // se lanza cuando se incumple una regla de negocio
{
    public Regla_negocio_exception(string mensaje) : base(mensaje){// Le pasara el mensaje a la clase padre
    }
}

public class No_autorizado_exception : Exception // se lanza cuando las credenciales no son válidas
{
    public No_autorizado_exception(string mensaje) : base(mensaje){// Le pasara el mensaje a la clase padre
    }
}
