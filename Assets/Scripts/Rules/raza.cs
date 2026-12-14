using System.Collections.Generic;

public abstract class Raza
{
    public abstract TipoRaza Tipo { get; }

    public abstract void UsarHabilidad (IPartida partida, Jugador usuario);

    public static Raza Crear(TipoRaza tipo)
    {
        switch (tipo)
        {
            case TipoRaza.Enano:    return new Enano();
            case TipoRaza.Elfo:     return new Elfo();
            case TipoRaza.NoMuerto: return new NoMuerto();
            case TipoRaza.Mago:     return new Mago();
            default:                return new Enano(); // seria bueno crear mas clases en un futuro asi tienen mas variedad
        }
    }
}

public class Enano : Raza // el enano levanta una carta gratis
{
    public override TipoRaza Tipo => TipoRaza.Enano;

    public override void UsarHabilidad(IPartida partida, Jugador usuario)
    {
      usuario.ActivarEscudo(); // activa el escudo del jugador  
    }
    
}

public class Elfo : Raza // el el elfo suma a su proximatirada mas puntos de dado
{
    public override TipoRaza Tipo => TipoRaza.Elfo;

    public override void UsarHabilidad(IPartida partida, Jugador usuario)
    {
        
        usuario.ActivarBonusElfo(Reglas.SuerteDelElfo); // activa el bonus del elfo

    }
    
}


public class NoMuerto : Raza    // robo de vida al objetivo apuntado y se cura a si mismo
{
    public override TipoRaza Tipo => TipoRaza.NoMuerto;

    public override void UsarHabilidad(IPartida partida, Jugador usuario)
    {
        Jugador objetivo = partida.Objetivo();

        if (objetivo == null || objetivo == usuario) return;
       
        int robo = Reglas.RoboVidaNoMuerto; // cuanta vida roba el no muerto al usar su habilidad
       
        if (robo > objetivo.hp) robo = objetivo.hp; // no robo mas de el total de hp

        // saca vidad al objetivo al enemigo apuntado
        objetivo.RecibirDanio(robo);
        // se cura a si mismo
        usuario.Curar(robo);

    }
    
}
public class Mago : Raza  // hace daño a todos los enemigos al usar su habilidad
{
    public override TipoRaza Tipo => TipoRaza.Mago;

    public override void UsarHabilidad(IPartida partida, Jugador usuario)
    {
        int danioGrupal = Reglas.DanioGrupalMago; // el daño que hace el mago a todos los enemigos

        foreach (Jugador enemigo in partida.Jugadores)
        {
            if (enemigo != usuario)
            {
                enemigo.RecibirDanio(danioGrupal);
            }
        }
    }
    
}