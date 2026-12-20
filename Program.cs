using proyecto5.Connection;
using proyecto5.Repositories;
using proyecto5.Screens;
using proyecto5.Services;

var db = new Database("autoservice.db");
db.Initialize();

var autoService = new AutoService(new AutoRepository(db));
var clienteService = new ClienteService(new ClienteRepository(db));
var alquilerService = new AlquilerService(new AlquilerRepository(db));

var screen = new MainScreen(autoService, clienteService, alquilerService);
screen.ShowScreen();
