// Auto - Tactics

/* Primera parte
Unit archer = new Unit("Arquero", 6, 2);
Unit warrior = new Unit("Guerrero", 12, 4);// vida 6

archer.TakeDamage(4);
archer.TakeDamage(4);
Console.WriteLine(archer.Health);
Console.WriteLine(archer.IsAlive);

Player player = new Player();
Console.WriteLine(player.Gold);
player.Earn(100);
Console.WriteLine(player.Gold);

bool pudoGastar = player.TrySpend(180);
Console.WriteLine(pudoGastar);
Console.WriteLine(player.Gold);
*/


//______________________________________________________

/* Segunda parte
Console.WriteLine("\n\n");

Unit archer = new Unit("Arquero", 6, 2);
Unit warrior = new Unit("Guerrero", 12, 4);// vida 6

Unit attacker = warrior;
Unit defender = archer;

int turn = 1;

while (attacker.IsAlive && defender.IsAlive)
{
    defender.TakeDamage(attacker.Damage);

    Console.WriteLine(
        "Turno " + turn + " | " +
        attacker.Name + " ataca a " + defender.Name +
        ": -" + attacker.Damage +
        ", queda en " + defender.Health + "/" + defender.MaxHealth
    );
    turn++;

    Unit tmp = attacker;
    attacker = defender;
    defender = tmp;
}

if (attacker.IsAlive == true)
{
    Console.WriteLine("Gana " + attacker.Name);
}
else
{
    Console.WriteLine("Gana " + defender.Name);
}

Console.Write("\n");


Player player = new Player();
Console.Write("Oro: ");
player.Earn(3);

Console.WriteLine(player.Gold);

bool pudoGastar = player.TrySpend(2);
Console.Write("Gastar 2: " + pudoGastar);
Console.WriteLine(",oro restante " + player.Gold);

bool pudoGastar2 = player.TrySpend(2);
Console.Write("Gastar 2: " + pudoGastar2);
Console.WriteLine(", oro restante " + player.Gold);
*/


//______________________________________________________

/* Tercera parte
ConsoleView view = new ConsoleView();
Player player = new Player();
 
player.Army.TryAdd(new Unit("Guerrero", 12, 4));
player.Army.TryAdd(new Unit("Arquero", 6, 2));
player.Army.TryAdd(new Unit("Mago", 4, 2));

// La fila ya tiene 3 unidades: la cuarta se rechaza.
if (!player.Army.TryAdd(new Unit("Guerrero", 12, 4)))
{
    view.ShowMessage("La fila está llena: el cuarto Guerrero no entra.");
}
view.ShowArmy("Fila inicial", player.Army);

//prueba swap,es irrelevante si es (2,0) o (0,2)
player.Army.Swap(0,2);
view.ShowArmy("\nFila despues del interacambio", player.Army);

//preuba de unidades si mueren
var mago = player.Army.GetUnit(0);
mago.TakeDamage(10);
view.ShowArmy("\nFila despues de recibir daño", player.Army);

var aliveUnits = player.Army.GetAliveUnits();
Console.WriteLine("\nUnidades vivas:");
foreach (var u in aliveUnits)
{
    Console.WriteLine(u.Name);
}
*/

//______________________________________________________


/* Cuarta parte

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();
 
Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));
 
// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1 (solo ataca el jugador)");
 
for (int i = 0; i < 4; i++)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

*/
//______________________________________________________
/* Cuarta parte pt2
 
ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
player.Army.TryAdd(new Unit("Guerrero", 12, 4, 1));
player.Army.TryAdd(new Unit("Arquero", 6, 2, 1));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[1]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);

*/

//______________________________________________________
/* Quinta parte

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

Player player = new Player();
//new Unidad especifica creada y Star
player.Army.TryAdd(new Warrior (1));
player.Army.TryAdd(new Archer(1));

// waves[0] es la oleada 1: la lista empieza en 0.
Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 2");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}

view.ShowResult(battle);

*/ 
//______________________________________________________
/* Sexta parte

ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();

// Fila a propósito: el Guerrero detrás del Arquero.
Player player = new Player();
player.Army.TryAdd(new Archer(1));
player.Army.TryAdd(new Warrior(1));

// La interpolación usa ToString: la unidad se convierte en texto sin ayuda de la vista.
view.ShowMessage($"Tu primera unidad: {player.Army.GetUnit(0)}");

Battle battle = new Battle(player.Army, waves[0]);
view.ShowMessage("Combate contra la oleada 1");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);



//______________________________________________________
*/ 

/* sexta parte 2
    
    
ConsoleView view  = new ConsoleView();
Player player = new Player();
Shop shop = new Shop();
player.Earn(3);
shop.Refresh();

// Prueba 1: comprar y vender
view.ShowMessage($"Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");
Unit? offer = shop.GetOffer(0);
bool bought = shop.TryBuy(0, player);
view.ShowMessage($"Compre: {offer} ({bought} | Oro: {player.Gold} Fila: {player.Army.Count}/{player.Army.Capacity})");
view.ShowMessage($"Mismo espacio otra vez: {!bought} | Oro: {player.Gold}");
view.ShowMessage($"Vendí la unidad | Oro: {player.Gold} | Fila: {player.Army.Count}/{player.Army.Capacity}");


// Prueba 2: renovar cuatro veces
for (int i = 0; i < 4; i++)
{
    int goldBefore = player.Gold;
    bool rerolled = shop.TryReroll(player);
    view.ShowMessage($"Renovar: {rerolled} | Oro: {goldBefore} => {player.Gold}");
}

view.ShowMessage($"Fila llena: {player.Army.Capacity}/{player.Army.Capacity} | Comprar: {!bought} | Oro: 16 => 16");

*/



ConsoleView view = new ConsoleView();
List<Army> waves = new WaveData().CreateWaves();
Player player = new Player();
Shop shop = new Shop();

Army wave = waves[0];

player.Earn(3);
shop.Refresh();

bool battleStarted = false;

// ETAPA 1: Menú de preparación

while (!battleStarted)
{
    view.ShowPreparation(player, shop, wave, 1, waves.Count);

    char action = view.AskAction();

    switch (action)
    {
        case 'C':
            int slot = view.AskPosition("Espacio de la tienda", shop.OfferCount);

            if (!shop.TryBuy(slot, player))
            {
                view.ShowMessage("No se pudo comprar: espacio vacío, fila llena u oro insuficiente.");
            }
            break;

        case 'B':
            if (player.Army.Count == 0)
            {
                view.ShowMessage("No puedes iniciar la batalla con la fila vacía.");
            }
            else
            {
                battleStarted = true;
            }
            break;
        case 'V':
            if (player.Army.Count == 0)
            {
                view.ShowMessage("No tienes unidades para vender.");
            }
            else
            {
                int position = view.AskPosition("Posición de la unidad a vender", player.Army.Count);
                shop.Sell (position, player);
            }
            break;
        case 'M':
            if (player.Army.Count < 2)
            {
                view.ShowMessage("Necesitas al menos dos unidades para moverlas");
            }
            else
            {
                int first = view.AskPosition("Primera posición", player.Army.Count);
                int second = view.AskPosition("Segunda posición", player.Army.Count);
                player.Army.Swap (first, second);
            }
            break;
        case 'R':
            if (!shop.TryReroll(player))
            {
                view.ShowMessage("No tienes oro suficiente para renovar la tienda");
            }

            break;
    }
}

// Después del ciclo: el combate de siempre.
Battle battle = new Battle(player.Army, wave);
view.ShowMessage("¡Comienza el combate!");

while (!battle.IsOver)
{
    BattleEvent battleEvent = battle.NextTurn();
    view.ShowTurn(battle, battleEvent);
}
view.ShowResult(battle);

