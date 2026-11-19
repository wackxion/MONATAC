# 📋 MONATAC — Backlog de Programación

Listado organizado de las tareas de programación del proyecto, agrupadas por área.
**Estado:** ✅ hecho · 🟡 en progreso · 🔜 pendiente.

> 📌 El backlog **completo y al día** de la **Etapa Final (online)** está en **Trello** (link en el README).
> Este archivo deja el registro de las etapas previas (HotSeat) + un resumen del online (sección 9).

---

## 1. Datos (capa `/Data`)
| Tarea | Estado |
|---|---|
| Enums `TipoAccion` y `TipoCarta` | ✅ |
| Clase `Jugador` (HP, monedas, mano) con encapsulamiento | ✅ |
| Clase abstracta `Carta` + 6 subtipos (herencia) | ✅ |
| Comodines (`Multiplicador`, `Dado`) y variantes (`BolsilloRoto`, `VampirismoDefensivo`) | ✅ |
| `Mazo` y `PilaDescarte` (con reciclado circular) | ✅ |
| `Config` (static, pasa datos entre escenas) | ✅ |

## 2. Reglas (capa `/Rules`)
| Tarea | Estado |
|---|---|
| Clase `Dado` (generación de azar) | ✅ |
| `FabricaDeCartas` — patrón Factory, arma las 54 cartas | ✅ |
| Control del flujo del turno (elegir → tirar → pasar) | ✅ |
| Condición de victoria (último jugador vivo) | ✅ |
| Clase `Partida` — flujo de ronda, turnos y victoria (SRP) | ✅ |
| Clase `GestorCartas` — resolución de cartas (bonus, comodines, descarte) y combate defensivo | ✅ |
| Grupales polimórficas (`AplicarATodos` + `ContextoGrupal`) | ✅ |

## 3. Acciones principales
| Tarea | Estado |
|---|---|
| Acción **Atacar** (3d4 + cartas) | ✅ |
| Acción **Curarse** (2d4 + cartas) | ✅ |
| Acción **Recolectar** (3d4 + comprar) | ✅ |
| Anunciar la acción antes de tirar los dados | ✅ |
| Elegir objetivo del ataque (rota rivales vivos) | ✅ |
| Acción **Descartar** (tira 1 carta, sin dados, pierde el turno) | ✅ |

## 4. Sistema de cartas
| Tarea | Estado |
|---|---|
| Comprar cartas al Recolectar (opcional, acumulable) | ✅ |
| Elegir qué cartas usar de la mano (`OnUsarCarta`) | ✅ |
| Bonus de cartas por polimorfismo (`BonusPara`) | ✅ |
| Orden fijo: dados extra → multiplicador → bonus | ✅ |
| Cartas defensivas automáticas (reflejo / absorción) — un solo uso | ✅ |
| Cartas de vencimiento con pago por uso | ✅ |
| Cartas grupales (Colecta, Exceso, Penitencia, Descarte, Ley Marcial) | ✅ |
| Descarte y mazo circular | ✅ |

## 5. Visual (capa `/Visual`)
| Tarea | Estado |
|---|---|
| 4 barras de HP con marca turno / objetivo / eliminado | ✅ |
| Dados en pantalla | ✅ |
| Monedas, cartel de turno y texto de estado | ✅ |
| Mano de cartas en pantalla (texto) | ✅ |
| Imágenes/sprites de cartas | ✅ |
| Animación hover de cartas | ✅ |
| 5º slot de mano (la mano máxima es 5) | ✅ |
| Animación de carta grupal (fade in/out, reverso, panel oscuro) | ✅ |
| Animación de barra de HP (transición suave al recibir daño/cura) | ✅ |
| Números flotantes de daño/cura sobre avatares (NumeroFlotante + SpawnerNumerosFlotantes) | ✅ |
| Animaciones de dados / daño / feedback | 🔜 |

## 6. Menú y escenas
| Tarea | Estado |
|---|---|
| Escena `MENU` con botones 2 / 3 / 4 jugadores | ✅ |
| Cargar la escena `juego` con la cantidad elegida | ✅ |
| Multijugador Online — **modo completo en red local** (ya no es placeholder) | ✅ |
| Pantalla de carga con barra de progreso ( LoadingScreen.cs ) | ✅ |
| Pantalla de selección de personajes y nombres ( SeleccionPersonajesManager.cs ) | ✅ |

## 7. Arquitectura y patrones
| Tarea | Estado |
|---|---|
| Organización en carpetas `/Data`, `/Rules`, `/Visual` | ✅ |
| Patrón **Singleton** (`GameManager.Instance`) | ✅ |
| Patrón **Factory** (`FabricaDeCartas`) | ✅ |
| Herencia + polimorfismo (cartas) | ✅ |
| Encapsulamiento del estado (`Jugador`) | ✅ |
| Separación de reglas y UI: `Partida` + `GestorCartas` (SRP) | ✅ |
| Diagramas UML (clases, estados, secuencia) | ✅ |

## 8b. Hito 3 — Juego integrado y flujo completo
| Tarea | Estado |
|---|---|
| Game loop completo: Menú → Config → Partida → Victoria → **Fin con Reiniciar / Volver al Menú** | ✅ |
| 2 mecánicas principales (cartas + acciones con dados) | ✅ |
| Mecánica adicional (descarte de mano) | ✅ |
| README con **MDA**, patrón justificado, arquitectura al día y guía rápida | ✅ |
| Ejecutable (build Windows) + `GrupoB_H3.zip` a Drive | ✅ |
| Repo público verificado | ✅ |

## 8. Hito 2 — Arquitectura MVP + DIP
| Tarea | Estado |
|---|---|
| `/Data` y `/Rules` sin motor gráfico (usar `System.Random`, no `UnityEngine.Random`) | ✅ |
| Persistencia de **3 datos** del menú → juego (jugadores + HP + rondas) vía `Config` + escena `Personalizacion` | ✅ |
| **Limitador de rondas** elegible en el menú (gana el de más HP al terminar) | ✅ |
| HP inicial elegible en el menú (valores exactos 50/100/150/200 a definir con el grupo) | 🟡 |
| Clase `abstract Accion` (herencia + polimorfismo) — creada y **usada** en `GameManager` (dados + efecto) | ✅ |
| **DIP**: `interface IVistaJuego` + `event` (el Presentador no conoce al GameManager) | ✅ |
| **MVP estricto**: `PresentadorJuego` en `/Rules` (Modelo `Partida`, Vista `GameManager`) — aplicado a "Cambiar Objetivo" | ✅ |
| **Acción secundaria nueva** `AccionDescartar` (herencia + polimorfismo): tira 1 carta, sin dados, pierde el turno | ✅ |

## 9. Online — TFI Etapa Final (red local, NGO)
| Tarea | Estado |
|---|---|
| Lobby online: crear / unirse, nombre, personaje, config validada (HP / rondas / tiempo de turno) | ✅ |
| Servidor autoritativo (la `Partida` corre solo en el server) + sincronización (NetworkVariable / NetworkList) | ✅ |
| Acciones por RPC, dados en el server, mano privada dirigida, resultado al emisor | ✅ |
| Pantalla de carga sincronizada + pulido (sonidos, botones, cartas por acción, rondas, animación grupal) | ✅ |
| **Tiempo límite de turno** (configurable; el server pasa el turno solo) | ✅ |
| **Reconexión** de clientes (ausente → vuelve a su lugar; Connection Approval + `playerId`) | ✅ |
| **Modo espectador** (unirse a mirar una partida en curso) | ✅ |
| Builds Windows + Linux | 🔜 |
| Lobby avanzado: **descubrir salas por LAN** | 🔜 |

---

## 🔜 Pendientes (backlog futuro, por prioridad)
1. **Builds** Windows + Linux y **video** de la entrega.
2. **Afinar balance / duración** de la partida (5–10 min).
3. **Cartas grupales más fieles** (ej. aviso visual de Ley Marcial, elección de carta en Descarte Grupal).
4. **Lobby avanzado — descubrir salas por LAN** (el modo espectador ya está hecho).
