Documentación del trabajo final CustTriple
Luis Angel Pimentel Clase, matrícula 2024-2573, Programación 2, 12 de diciembre de 2026.

Idea del Proyecto. 
Buenas noches soy luis angel y voy a hablar 
de la idea general del proyecto. Esta idea 
esta basado en uno de los deportes mas 
populares de la actualidad sobretodo en la 
republica dominicana que es el baloncesto 
que seria el segundo deporte mas popular 
del pais solo por detrás del beisbol y que 
hace mi sistema entonces ? muy simple  
Este sistema lo que hace es administrar una 
liga completa de baloncesto pero de una 
manera customizada es decir que tienes el 
control de hacer lo que quieras desde crear 
equipos hasta jugadores y personalizar las 
estadísticas de los jugadores a parte de 
también crear estadísticas de por vida tanto 
de jugadores como equipos también editar 
la ubicación de los equipos entre otras 
cosas. 
Este proyecto tiene como nombre 
CustTriple Esta desarrollado en C# en el 
backend  Y vainilla ósea JavaScript puro a 
parte de CSS y HTML en el frontend. 
¿ Y a que Necesidad Responde ? 
Puede ser Útil  Para analistas abermétricos 
del baloncesto y así Poder hacer 
Predicciones de equipos y jugadores de la 
liga de baloncesto y también para fanáticos 
que juegan en ligas amateurs o en modo 
dinastía en NBA 2K20 , 22 , 26 etc. etc.… y 
quieran llevar las estadísticas de su liga local 
de barrio o en su partida de nba y así no 


Objetivos
El objetivo general es diseñar un sistema web para controlar una liga de baloncesto aplicando la programación orientada a objetos.
Los objetivos específicos son registrar equipos, jugadores y entrenadores, programar partidos y actualizar las posiciones, conservar el historial de temporadas y campeones, y separar el sistema en capas con responsabilidades claras.
Requerimientos base
El proyecto se inspira en los requisitos del trabajo final, que piden conexión a base de datos, separación de capas, arquitectura distribuida y un frontend con una de las tecnologías permitidas. En este caso se usa JavaScript puro.
Como requerimientos funcionales, el sistema debe crear, consultar, editar y eliminar equipos y jugadores, asignar entrenadores, programar partidos, registrar resultados, actualizar la tabla y guardar temporadas y estadios.
Como requerimientos no funcionales, el backend usa C Sharp con .NET 10 y Entity Framework Core, la base de datos es SQL Server, la interfaz usa HTML, CSS y JavaScript, y el mapa requiere conexión a Internet.
Reglas de negocio
Un equipo no puede jugar contra sí mismo. Un partido no puede terminar en empate ni recibir dos resultados. Un equipo puede jugar un máximo de 90 partidos por año. El nombre de cada equipo es único, el dorsal no se repite dentro de un equipo y cada equipo tiene un solo entrenador.
Cada equipo tiene un solo récord por temporada y cada temporada admite un solo campeón. Una victoria vale 2 puntos y una derrota vale 1 punto. La interfaz no permite eliminar un equipo que tenga partidos en el calendario.
Diseño preliminar
La clase abstracta Persona contiene el identificador, el nombre, el apellido y la fecha de nacimiento. Jugador y Entrenador heredan de ella. Jugador agrega dorsal, posición, altura, foto, equipo y estadísticas. Entrenador agrega los años de experiencia y el equipo.
Equipo agrupa una lista de jugadores y puede tener un entrenador. Partido relaciona un equipo local con un equipo visitante y puede tener un Resultado. Posicion y Temporada se relacionan con un equipo. Estadio guarda la información de cada cancha.
Implementación inicial
El avance inicial consistió en crear las clases principales, como Persona, Jugador, Entrenador, Equipo y Partido, junto con métodos sencillos para manipular sus objetos. Por ejemplo, Equipo permite agregar un jugador, remover un jugador y obtener la plantilla ordenada por dorsal. Sobre esa base se agregaron la API, la base de datos y la interfaz web.
Aplicación de la programación orientada a objetos
Clases normales
Equipo, Partido, Resultado, Posicion, Temporada y Estadio representan las entidades de la liga. Jugador y Entrenador son clases concretas derivadas de Persona. Las propiedades guardan la información y los métodos realizan acciones. Partido registra un resultado y obtiene el ganador, Resultado calcula la diferencia de puntos y Posicion actualiza las victorias, las derrotas y los puntos.
Constructores
Los constructores inicializan los objetos al crearlos. El constructor de Partido impide que un equipo juegue contra sí mismo, el constructor de Resultado rechaza los empates y los constructores de Jugador y Entrenador reutilizan el constructor de Persona.
Clases abstractas y herencia
Persona es una clase abstracta, por lo que no se crean objetos directamente de ella. Declara el método abstracto ObtenerRol. Jugador lo implementa devolviendo Jugador, y Entrenador lo implementa devolviendo Entrenador.
Sobrecarga de métodos
La sobrecarga permite usar un mismo nombre con diferentes parámetros. BuscarJugador puede recibir un número de identificación o un nombre. RegistrarResultado puede recibir los dos marcadores o un objeto Resultado.
Separación de capas
La capa de presentación es el frontend y muestra las pantallas. Los controladores reciben las peticiones. Los servicios aplican las reglas de negocio. Los repositorios acceden a los datos. Los modelos representan las entidades. Algunas operaciones de temporadas y de eliminación de la liga usan el contexto de datos directamente desde el servicio.
Arquitectura distribuida
El sistema separa la aplicación en tres partes que se comunican entre sí. El navegador ejecuta el frontend, servido en el puerto 5500. El frontend envía peticiones HTTP con datos JSON a la API, que trabaja en el puerto 5134. La API se conecta con SQL Server. En el ambiente de desarrollo, las tres partes pueden ejecutarse en la misma computadora.
Conexión a base de datos
La conexión se realiza con Entity Framework Core mediante la clase LigaDbContext y la cadena de conexión del archivo appsettings.json. La base de datos se llama LigaBaloncestoDb. Las migraciones crean y actualizan las tablas de equipos, jugadores, entrenadores, partidos, resultados, posiciones, temporadas y estadios.
Funcionamiento principal
Para registrar un resultado, el usuario escribe los dos marcadores. El frontend los envía a la API, el servicio comprueba que el partido exista y que no haya empate, el partido cambia a finalizado y se actualizan las posiciones de ambos equipos.
Instalación y ejecución
Primero se abre el proyecto Backend en Visual Studio y se revisa la cadena de conexión. Luego se ejecuta el comando Update-Database en la Consola del Administrador de paquetes y se inicia la API con el perfil http. Después, desde la carpeta frontend, se ejecuta npx serve -l 5500 y se abre esa dirección local en el navegador.
tener que estar usando hojas de calculo en 
Excel para hacerlo más amigable con el 
usuario.
