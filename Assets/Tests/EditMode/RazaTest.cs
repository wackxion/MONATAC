using NUnit.Framework;

[TestFixture]
public class RazaTest
{
    [Test]
    public void NoMuerto_RobarVIdaObjetivo()
    {
        Partida partida = new Partida(2, 40);
        partida.ElegirObjetivoPorDefecto();

        Jugador usuario = partida.Actual();
        Jugador objetivo = partida.Objetivo();

        usuario.RecibirDanio(10);

        new NoMuerto().UsarHabilidad(partida, usuario);

        Assert.AreEqual(35, objetivo.hp, "El objetivo debe perder 5 de vidad y pasar de tener 40 a 35");
        Assert.AreEqual(35, usuario.hp, "El no muerto debe curarce  30 a 35");
    }

    [Test]
    public void Enano_ActivarEscudo()
    {
        Partida partida = new Partida(2, 40);
        partida.ElegirObjetivoPorDefecto();

        Jugador usuario = partida.Actual();
        
        usuario.RecibirDanio(10);
        new Enano().UsarHabilidad(partida, usuario);
        usuario.RecibirDanio(10);

        Assert.AreEqual(30, usuario.hp, "El enano debe activar el escudo y no recibir daño");
        Assert.IsFalse(usuario.escudoActivo, "El escudo debe desactivarse después de recibir daño");    

    }

    [Test]
    public void Enano_EscudoTrue()
    {
        Partida partida = new Partida(2, 40);
        partida.ElegirObjetivoPorDefecto();

        Jugador usuario = partida.Actual();
        
        new Enano().UsarHabilidad(partida, usuario);

        Assert.IsTrue(usuario.escudoActivo, "El escudo debe estar activo después de usar la habilidad del enano");    

    }
    [Test]
    public void Mago_DanioGrupal()
    {
        Partida partida = new Partida(4, 40);

        Jugador usuario = partida.Jugadores[0];  // Mago
        Jugador enemigo1 = partida.Jugadores[1];
        Jugador enemigo2 = partida.Jugadores[2];
        Jugador enemigo3 = partida.Jugadores[3];

        new Mago().UsarHabilidad(partida, usuario); // el usuario usa su habilidad de mago 

        Assert.AreEqual(37, enemigo1.hp, "El primer enemigo debe recibir 3 de daño");
        Assert.AreEqual(37, enemigo2.hp, "El segundo enemigo debe recibir 3 de daño");
        Assert.AreEqual(37, enemigo3.hp, "El tercer enemigo debe recibir 3 de daño");
        Assert.AreEqual(40, usuario.hp, "El mago NO resive daño");
    }

    [Test]
    public void suerte_del_elfo()
    {
        Partida partida = new Partida(2, 40);

        Jugador usuario = partida.Actual();  // Elfo

        Assert.AreEqual(0, usuario.bonusTiradaElfo, "El elfo no debe tener bonus de tirada antes de usar su habilidad");

        new Elfo().UsarHabilidad(partida, usuario); // el usuario usa su habilidad de mago 

        Assert.AreEqual(Reglas.SuerteDelElfo, usuario.bonusTiradaElfo, "El elfo debe tener un bonus de 5 a la tirada del dado");
    }


}