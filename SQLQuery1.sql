
 CREATE TABLE Player
(
    PlayerName VARCHAR (50) PRIMARY KEY,
    PlayerAge INT,
    PlayerRating INT
);


CREATE TABLE Teams
(
    TeamName VARCHAR(50),
    PlayerName VARCHAR(50),
    PRIMARY KEY (TeamName, PlayerName),
    FOREIGN KEY (PlayerName) REFERENCES Player(PlayerName)
);

CREATE TABLE PlayerValue
(
    PlayerName VARCHAR (50),
    MarketValue INT,
    PRIMARY KEY (PlayerName, MarketValue),
    FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
);

Create Table Position
(
    PlayerName VARCHAR (50),
    PlayerPosition VARCHAR (3),
    FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
)

--CREATE TABLE PlayerValue
--(
--    PlayerName VARCHAR (50),
--    MarketValue INT,
--    PRIMARY KEY (PlayerName, MarketValue),
--    FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
--);

--Create Table Position
--(
--    PlayerName VARCHAR (50),
--    PlayerPosition VARCHAR (3),
--    FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
--)




INSERT INTO Player VALUES ('Cole Palmer',22,86);
INSERT INTO Player VALUES ('Bruno Fernandes',30,88);
INSERT INTO Player VALUES ('Marcus Rashford',27,83);
INSERT INTO Player VALUES ('Erling Haaland',24,90);
INSERT INTO Player VALUES ('Didier Drogba',32,86);
INSERT INTO Player VALUES ('Harry Maguire',32,82);
INSERT INTO Player VALUES ('Rodri',28,87);
INSERT INTO Player VALUES ('Peter Jansen',26,94);
INSERT INTO Player VALUES ('Jake Potter',29,89);
INSERT INTO Player VALUES ('Masmud Ibrahim',24,88);
INSERT INTO Player VALUES ('Patrick French',23,92);
INSERT INTO Player VALUES ('Rory Slater',17,82);
INSERT INTO Player VALUES ('Archie Spike', 17, 83);
INSERT INTO Player VALUES ('Ozzy Sullivan', 18, 84);
INSERT INTO Player VALUES ('Tobias Van Heyningen', 18, 85);
INSERT INTO Player VALUES ('Henry Sweetman', 17, 82);
INSERT INTO Player VALUES ('Nathan Ashwell', 17, 84);
INSERT INTO Player VALUES ('Bukayo Saka', 23, 88);
INSERT INTO Player VALUES ('Gabriel Martinelli', 24, 86);
INSERT INTO Player VALUES ('Thierry Henry', 28, 92);
INSERT INTO Player VALUES ('Dennis Bergkamp', 29, 91);
INSERT INTO Player VALUES ('Martin Odegaard', 26, 88);
INSERT INTO Player VALUES ('William Saliba', 24, 86);
INSERT INTO Player VALUES ('Gabriel Magalhaes', 27, 85);
INSERT INTO Player VALUES ('David Raya', 29, 84);
INSERT INTO Player VALUES ('Riccardo Calafiori', 23, 83);
INSERT INTO Player VALUES ('Ben White', 27, 85);
INSERT INTO Player VALUES ('Mikel Merino', 28, 87);
INSERT INTO Player VALUES ('Mohamed Salah', 29, 91);
INSERT INTO Player VALUES ('Darwin Nunez', 25, 86);
INSERT INTO Player VALUES ('Luis Diaz', 27, 86);
INSERT INTO Player VALUES ('Florian Wirtz', 22, 90);
INSERT INTO Player VALUES ('Steven Gerrard', 28, 92);
INSERT INTO Player VALUES ('Ryan Gravenberch', 23, 84);
INSERT INTO Player VALUES ('Jeremie Frimpong', 25, 85);
INSERT INTO Player VALUES ('Jamie Carragher', 28, 87);
INSERT INTO Player VALUES ('Virgil Van Dijk', 29, 89);
INSERT INTO Player VALUES ('Milos Kerkez', 22, 82);
INSERT INTO Player VALUES ('Alisson Becker', 30, 90);
INSERT INTO Player VALUES ('Gareth Bale', 29, 89);
INSERT INTO Player VALUES ('Harry Kane', 30, 91);
INSERT INTO Player VALUES ('Heung Min Son', 30, 88);
INSERT INTO Player VALUES ('James Maddison', 28, 87);
INSERT INTO Player VALUES ('Luka Modric', 30, 92);
INSERT INTO Player VALUES ('Lucas Bergvall', 21, 83);
INSERT INTO Player VALUES ('Pedro Porro', 26, 85);
INSERT INTO Player VALUES ('Micky Van de Ven', 25, 86);
INSERT INTO Player VALUES ('Jan Vertonghen', 30, 85);
INSERT INTO Player VALUES ('Destiny Udogie', 23, 84);
INSERT INTO Player VALUES ('Guglielmo Vicario', 29, 84);
INSERT INTO Player VALUES ('Ashley Barnes', 28, 82);
INSERT INTO Player VALUES ('Chris Wood', 29, 83);
INSERT INTO Player VALUES ('Dwight McNeil', 26, 84);
INSERT INTO Player VALUES ('Jonjo Shelvey', 29, 82);
INSERT INTO Player VALUES ('Sean Dyche', 30, 80);
INSERT INTO Player VALUES ('Andros Townsend', 30, 82);
INSERT INTO Player VALUES ('Kyle Walker', 30, 87);
INSERT INTO Player VALUES ('Ben Mee', 30, 82);
INSERT INTO Player VALUES ('James Tarkowski', 28, 83);
INSERT INTO Player VALUES ('Charlie Taylor', 27, 81);
INSERT INTO Player VALUES ('Nick Pope', 29, 85);
INSERT INTO Player VALUES ('Riyad Mahrez', 28, 88);
INSERT INTO Player VALUES ('Jamie Vardy', 30, 87);
INSERT INTO Player VALUES ('Demarai Gray', 27, 83);
INSERT INTO Player VALUES ('Danny Drinkwater', 28, 82);
INSERT INTO Player VALUES ('Ngolo Kante', 29, 89);
INSERT INTO Player VALUES ('Wilfred Ndidi', 27, 85);
INSERT INTO Player VALUES ('Ricardo Pereira', 29, 85);
INSERT INTO Player VALUES ('Wes Morgan', 30, 82);
INSERT INTO Player VALUES ('Wout Faes', 28, 83);
INSERT INTO Player VALUES ('Ben Chilwell', 27, 85);
INSERT INTO Player VALUES ('Kasper Schmeichel', 30, 86);
INSERT INTO Player VALUES ('Jonathon Walters', 28, 82);
INSERT INTO Player VALUES ('Peter Crouch', 29, 85);
INSERT INTO Player VALUES ('Matthew Etherington', 27, 82);
INSERT INTO Player VALUES ('Wilson Palacios', 28, 81);
INSERT INTO Player VALUES ('Steven Nzonzi', 26, 84);
INSERT INTO Player VALUES ('Charlie Adam', 28, 82);
INSERT INTO Player VALUES ('Erik Pieters', 29, 83);
INSERT INTO Player VALUES ('Ryan Shawcross', 30, 84);
INSERT INTO Player VALUES ('Robert Huth', 30, 84);
INSERT INTO Player VALUES ('Geoff Cameron', 28, 81);
INSERT INTO Player VALUES ('Asmir Begovic', 29, 85);
INSERT INTO Player VALUES ('Kevin Davies', 29, 83);
INSERT INTO Player VALUES ('Nicolas Anelka', 30, 89);
INSERT INTO Player VALUES ('El Hadji Diouf', 28, 84);
INSERT INTO Player VALUES ('Jay Jay Okocha', 30, 91);
INSERT INTO Player VALUES ('Kevin Nolan', 28, 83);
INSERT INTO Player VALUES ('Gudni Bergsson', 29, 82);
INSERT INTO Player VALUES ('Gary Cahill', 28, 86);
INSERT INTO Player VALUES ('Fernando Hierro', 30, 92);
INSERT INTO Player VALUES ('Wayne Rooney', 27, 88);
INSERT INTO Player VALUES ('Paul Scholes', 33, 85);
INSERT INTO Player VALUES ('Kobbie Mainoo', 20, 82);
INSERT INTO Player VALUES ('Gary Neville', 34, 86);
INSERT INTO Player VALUES ('Leny Yoro', 19, 83);
INSERT INTO Player VALUES ('Patrice Evra', 28, 85);
INSERT INTO Player VALUES ('David De Gea', 30, 91);
INSERT INTO Player VALUES ('Cesar Azpilicueta', 34, 83);
INSERT INTO Player VALUES ('John Terry', 30, 87);
INSERT INTO Player VALUES ('David Luiz', 27, 84);
INSERT INTO Player VALUES ('Ashley Cole', 31, 85);
INSERT INTO Player VALUES ('Robert Sanchez', 26, 83);
INSERT INTO Player VALUES ('Raheem Sterling', 29, 85);
INSERT INTO Player VALUES ('Leroy Sane', 28, 86);
INSERT INTO Player VALUES ('Kevin De Bruyne', 33, 91);
INSERT INTO Player VALUES ('Yaya Toure', 34, 88);
INSERT INTO Player VALUES ('Josko Gvardiol', 23, 85);
INSERT INTO Player VALUES ('Ruben Dias', 27, 87);
INSERT INTO Player VALUES ('Vincent Kompany', 35, 86);
INSERT INTO Player VALUES ('Rico Lewis', 20, 82);
INSERT INTO Player VALUES ('Gianluigi Donnarumma', 26, 90);
INSERT INTO Player VALUES ('Leon Bailey', 26, 83);
INSERT INTO Player VALUES ('Andre Viera Almeida', 22, 94);
INSERT INTO Player VALUES ('Jack Grealish', 29, 86);
INSERT INTO Player VALUES ('Youri Tielemans', 28, 84);
INSERT INTO Player VALUES ('John McGinn', 30, 83);
INSERT INTO Player VALUES ('Gareth Barry', 34, 85);
INSERT INTO Player VALUES ('Micah Richards', 31, 84);
INSERT INTO Player VALUES ('Tyrone Mings', 30, 82);
INSERT INTO Player VALUES ('Ezri Konsa', 27, 83);
INSERT INTO Player VALUES ('Lucas Digne', 30, 84);
INSERT INTO Player VALUES ('Emiliano Martinez', 32, 87);


INSERT INTO Teams VALUES ('Chelsea', 'Cole Palmer');
INSERT INTO Teams VALUES ('Chelsea', 'Didier Drogba');
INSERT INTO Teams VALUES ('Chelsea', 'Rory Slater');
INSERT INTO Teams VALUES ('Manchester United', 'Bruno Fernandes');
INSERT INTO Teams VALUES ('Manchester United', 'Marcus Rashford');
INSERT INTO Teams VALUES ('Manchester United', 'Harry Maguire');
INSERT INTO Teams VALUES ('Manchester City', 'Erling Haaland');
INSERT INTO Teams VALUES ('Manchester City', 'Rodri');
INSERT INTO Teams VALUES ('Kingston FC', 'Jake Potter');
INSERT INTO Teams VALUES ('Kingston FC', 'Patrick French');
INSERT INTO Teams VALUES ('Kingston FC', 'Peter Jansen');
INSERT INTO Teams VALUES ('Kingston FC', 'Masmud Ibrahim');
INSERT INTO Teams VALUES ('Kingston FC', 'Archie Spike');
INSERT INTO Teams VALUES ('Kingston FC', 'Ozzy Sullivan');
INSERT INTO Teams VALUES ('Kingston FC', 'Elliot Dixon');
INSERT INTO Teams VALUES ('Kingston FC', 'Dominic Carter');
INSERT INTO Teams VALUES ('Kingston FC', 'Paul Pogba');
INSERT INTO Teams VALUES ('Kingston FC', 'Matthijs De Ligt');
INSERT INTO Teams VALUES ('Kingston FC', 'Pablo Marin');
INSERT INTO Teams VALUES ('Kingston FC', 'Alfie Hall');
INSERT INTO Teams VALUES ('Manchester United', 'Tobias Van Heyningen');
INSERT INTO Teams VALUES ('Manchester United', 'Henry Sweetman');
INSERT INTO Teams VALUES ('Tottenham', 'Nathan Ashwell');
INSERT INTO Teams VALUES ('Arsenal', 'Bukayo Saka');
INSERT INTO Teams VALUES ('Arsenal', 'Gabriel Martinelli');
INSERT INTO Teams VALUES ('Arsenal', 'Thierry Henry');
INSERT INTO Teams VALUES ('Arsenal', 'Dennis Bergkamp');
INSERT INTO Teams VALUES ('Arsenal', 'Martin Odegaard');
INSERT INTO Teams VALUES ('Arsenal', 'William Saliba');
INSERT INTO Teams VALUES ('Arsenal', 'Gabriel Magalhaes');
INSERT INTO Teams VALUES ('Arsenal', 'David Raya');
INSERT INTO Teams VALUES ('Arsenal', 'Riccardo Calafiori');
INSERT INTO Teams VALUES ('Arsenal', 'Ben White');
INSERT INTO Teams VALUES ('Arsenal', 'Mikel Merino');
INSERT INTO Teams VALUES ('Liverpool', 'Mohamed Salah');
INSERT INTO Teams VALUES ('Liverpool', 'Darwin Nunez');
INSERT INTO Teams VALUES ('Liverpool', 'Luis Diaz');
INSERT INTO Teams VALUES ('Liverpool', 'Florian Wirtz');
INSERT INTO Teams VALUES ('Liverpool', 'Steven Gerrard');
INSERT INTO Teams VALUES ('Liverpool', 'Ryan Gravenberch');
INSERT INTO Teams VALUES ('Liverpool', 'Jeremie Frimpong');
INSERT INTO Teams VALUES ('Liverpool', 'Jamie Carragher');
INSERT INTO Teams VALUES ('Liverpool', 'Virgil Van Dijk');
INSERT INTO Teams VALUES ('Liverpool', 'Milos Kerkez');
INSERT INTO Teams VALUES ('Liverpool', 'Alisson Becker');
INSERT INTO Teams VALUES ('Tottenham', 'Gareth Bale');
INSERT INTO Teams VALUES ('Tottenham', 'Harry Kane');
INSERT INTO Teams VALUES ('Tottenham', 'Heung Min Son');
INSERT INTO Teams VALUES ('Tottenham', 'James Maddison');
INSERT INTO Teams VALUES ('Tottenham', 'Luka Modric');
INSERT INTO Teams VALUES ('Tottenham', 'Lucas Bergvall');
INSERT INTO Teams VALUES ('Tottenham', 'Pedro Porro');
INSERT INTO Teams VALUES ('Tottenham', 'Micky Van de Ven');
INSERT INTO Teams VALUES ('Tottenham', 'Jan Vertonghen');
INSERT INTO Teams VALUES ('Tottenham', 'Destiny Udogie');
INSERT INTO Teams VALUES ('Tottenham', 'Guglielmo Vicario');
INSERT INTO Teams VALUES ('Burnley', 'Ashley Barnes');
INSERT INTO Teams VALUES ('Burnley', 'Chris Wood');
INSERT INTO Teams VALUES ('Burnley', 'Dwight McNeil');
INSERT INTO Teams VALUES ('Burnley', 'Jonjo Shelvey');
INSERT INTO Teams VALUES ('Burnley', 'Sean Dyche');
INSERT INTO Teams VALUES ('Burnley', 'Andros Townsend');
INSERT INTO Teams VALUES ('Burnley', 'Kyle Walker');
INSERT INTO Teams VALUES ('Burnley', 'Ben Mee');
INSERT INTO Teams VALUES ('Burnley', 'James Tarkowski');
INSERT INTO Teams VALUES ('Burnley', 'Charlie Taylor');
INSERT INTO Teams VALUES ('Burnley', 'Nick Pope');
INSERT INTO Teams VALUES ('Leicester City', 'Riyad Mahrez');
INSERT INTO Teams VALUES ('Leicester City', 'Jamie Vardy');
INSERT INTO Teams VALUES ('Leicester City', 'Demarai Gray');
INSERT INTO Teams VALUES ('Leicester City', 'Danny Drinkwater');
INSERT INTO Teams VALUES ('Leicester City', 'Ngolo Kante');
INSERT INTO Teams VALUES ('Leicester City', 'Wilfred Ndidi');
INSERT INTO Teams VALUES ('Leicester City', 'Ricardo Pereira');
INSERT INTO Teams VALUES ('Leicester City', 'Wes Morgan');
INSERT INTO Teams VALUES ('Leicester City', 'Wout Faes');
INSERT INTO Teams VALUES ('Leicester City', 'Ben Chilwell');
INSERT INTO Teams VALUES ('Leicester City', 'Kasper Schmeichel');
INSERT INTO Teams VALUES ('Stoke City', 'Jonathon Walters');
INSERT INTO Teams VALUES ('Stoke City', 'Peter Crouch');
INSERT INTO Teams VALUES ('Stoke City', 'Matthew Etherington');
INSERT INTO Teams VALUES ('Stoke City', 'Wilson Palacios');
INSERT INTO Teams VALUES ('Stoke City', 'Steven Nzonzi');
INSERT INTO Teams VALUES ('Stoke City', 'Charlie Adam');
INSERT INTO Teams VALUES ('Stoke City', 'Erik Pieters');
INSERT INTO Teams VALUES ('Stoke City', 'Ryan Shawcross');
INSERT INTO Teams VALUES ('Stoke City', 'Robert Huth');
INSERT INTO Teams VALUES ('Stoke City', 'Geoff Cameron');
INSERT INTO Teams VALUES ('Stoke City', 'Asmir Begovic');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Kevin Davies');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Nicolas Anelka');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'El Hadji Diouf');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Jay Jay Okocha');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Kevin Nolan');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Gudni Bergsson');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Gary Cahill');
INSERT INTO Teams VALUES ('Bolton Wanderers', 'Fernando Hierro');
INSERT INTO Teams VALUES ('Manchester United', 'Wayne Rooney');
INSERT INTO Teams VALUES ('Manchester United', 'Paul Scholes');
INSERT INTO Teams VALUES ('Manchester United', 'Kobbie Mainoo');
INSERT INTO Teams VALUES ('Manchester United', 'Gary Neville');
INSERT INTO Teams VALUES ('Manchester United', 'Leny Yoro');
INSERT INTO Teams VALUES ('Manchester United', 'Patrice Evra');
INSERT INTO Teams VALUES ('Manchester United', 'David De Gea');
INSERT INTO Teams VALUES ('Chelsea', 'Cesar Azpilicueta');
INSERT INTO Teams VALUES ('Chelsea', 'John Terry');
INSERT INTO Teams VALUES ('Chelsea', 'David Luiz');
INSERT INTO Teams VALUES ('Chelsea', 'Ashley Cole');
INSERT INTO Teams VALUES ('Chelsea', 'Robert Sanchez');
INSERT INTO Teams VALUES ('Manchester City', 'Raheem Sterling');
INSERT INTO Teams VALUES ('Manchester City', 'Leroy Sane');
INSERT INTO Teams VALUES ('Manchester City', 'Kevin De Bruyne');
INSERT INTO Teams VALUES ('Manchester City', 'Yaya Toure');
INSERT INTO Teams VALUES ('Manchester City', 'Josko Gvardiol');
INSERT INTO Teams VALUES ('Manchester City', 'Ruben Dias');
INSERT INTO Teams VALUES ('Manchester City', 'Vincent Kompany');
INSERT INTO Teams VALUES ('Manchester City', 'Rico Lewis');
INSERT INTO Teams VALUES ('Manchester City', 'Gianluigi Donnarumma');
INSERT INTO Teams VALUES ('Aston Villa', 'Leon Bailey');
INSERT INTO Teams VALUES ('Aston Villa', 'Andre Viera Almeida');
INSERT INTO Teams VALUES ('Aston Villa', 'Jack Grealish');
INSERT INTO Teams VALUES ('Aston Villa', 'Youri Tielemans');
INSERT INTO Teams VALUES ('Aston Villa', 'John McGinn');
INSERT INTO Teams VALUES ('Aston Villa', 'Gareth Barry');
INSERT INTO Teams VALUES ('Aston Villa', 'Micah Richards');
INSERT INTO Teams VALUES ('Aston Villa', 'Tyrone Mings');
INSERT INTO Teams VALUES ('Aston Villa', 'Ezri Konsa');
INSERT INTO Teams VALUES ('Aston Villa', 'Lucas Digne');
INSERT INTO Teams VALUES ('Aston Villa', 'Emiliano Martinez');


INSERT INTO PlayerValue VALUES ('Cole Palmer',80000000);
INSERT INTO PlayerValue VALUES ('Bruno Fernandes',70000000);
INSERT INTO PlayerValue VALUES ('Marcus Rashford',45000000);
INSERT INTO PlayerValue VALUES ('Erling Haaland',120000000);
INSERT INTO PlayerValue VALUES ('Didier Drogba',37500000);
INSERT INTO PlayerValue VALUES ('Harry Maguire',25000000);
INSERT INTO PlayerValue VALUES ('Rodri',90000000);
INSERT INTO PlayerValue VALUES ('Peter Jansen',135000000);
INSERT INTO PlayerValue VALUES ('Jake Potter',75000000);
INSERT INTO PlayerValue VALUES ('Masmud Ibrahim',90000000);
INSERT INTO PlayerValue VALUES ('Patrick French',150000000);
INSERT INTO PlayerValue VALUES ('Rory Slater',20000000);
INSERT INTO PlayerValue VALUES ('Archie Spike',40000000);
INSERT INTO PlayerValue VALUES ('Ozzy Sullivan',50000000);
INSERT INTO PlayerValue VALUES ('Tobias Van Heyningen',52000000);
INSERT INTO PlayerValue VALUES ('Henry Sweetman',38000000);
INSERT INTO PlayerValue VALUES ('Nathan Ashwell',45000000);
INSERT INTO PlayerValue VALUES ('Bukayo Saka',120000000);
INSERT INTO PlayerValue VALUES ('Gabriel Martinelli',100000000);
INSERT INTO PlayerValue VALUES ('Thierry Henry',130000000);
INSERT INTO PlayerValue VALUES ('Dennis Bergkamp',125000000);
INSERT INTO PlayerValue VALUES ('Martin Odegaard',115000000);
INSERT INTO PlayerValue VALUES ('William Saliba',90000000);
INSERT INTO PlayerValue VALUES ('Gabriel Magalhaes',85000000);
INSERT INTO PlayerValue VALUES ('David Raya',70000000);
INSERT INTO PlayerValue VALUES ('Riccardo Calafiori',65000000);
INSERT INTO PlayerValue VALUES ('Ben White',80000000);
INSERT INTO PlayerValue VALUES ('Mikel Merino',95000000);
INSERT INTO PlayerValue VALUES ('Mohamed Salah',150000000);
INSERT INTO PlayerValue VALUES ('Darwin Nunez',100000000);
INSERT INTO PlayerValue VALUES ('Luis Diaz',90000000);
INSERT INTO PlayerValue VALUES ('Florian Wirtz',140000000);
INSERT INTO PlayerValue VALUES ('Steven Gerrard',145000000);
INSERT INTO PlayerValue VALUES ('Ryan Gravenberch',75000000);
INSERT INTO PlayerValue VALUES ('Jeremie Frimpong',85000000);
INSERT INTO PlayerValue VALUES ('Jamie Carragher',95000000);
INSERT INTO PlayerValue VALUES ('Virgil Van Dijk',135000000);
INSERT INTO PlayerValue VALUES ('Milos Kerkez',60000000);
INSERT INTO PlayerValue VALUES ('Alisson Becker',125000000);
INSERT INTO PlayerValue VALUES ('Gareth Bale',100000000);
INSERT INTO PlayerValue VALUES ('Harry Kane',140000000);
INSERT INTO PlayerValue VALUES ('Heung Min Son',115000000);
INSERT INTO PlayerValue VALUES ('James Maddison',95000000);
INSERT INTO PlayerValue VALUES ('Luka Modric',150000000);
INSERT INTO PlayerValue VALUES ('Lucas Bergvall',60000000);
INSERT INTO PlayerValue VALUES ('Pedro Porro',75000000);
INSERT INTO PlayerValue VALUES ('Micky Van de Ven',90000000);
INSERT INTO PlayerValue VALUES ('Jan Vertonghen',80000000);
INSERT INTO PlayerValue VALUES ('Destiny Udogie',70000000);
INSERT INTO PlayerValue VALUES ('Guglielmo Vicario',65000000);
INSERT INTO PlayerValue VALUES ('Ashley Barnes',40000000);
INSERT INTO PlayerValue VALUES ('Chris Wood',50000000);
INSERT INTO PlayerValue VALUES ('Dwight McNeil',70000000);
INSERT INTO PlayerValue VALUES ('Jonjo Shelvey',45000000);
INSERT INTO PlayerValue VALUES ('Sean Dyche',30000000);
INSERT INTO PlayerValue VALUES ('Andros Townsend',48000000);
INSERT INTO PlayerValue VALUES ('Kyle Walker',95000000);
INSERT INTO PlayerValue VALUES ('Ben Mee',45000000);
INSERT INTO PlayerValue VALUES ('James Tarkowski',60000000);
INSERT INTO PlayerValue VALUES ('Charlie Taylor',40000000);
INSERT INTO PlayerValue VALUES ('Nick Pope',80000000);
INSERT INTO PlayerValue VALUES ('Riyad Mahrez',95000000);
INSERT INTO PlayerValue VALUES ('Jamie Vardy',90000000);
INSERT INTO PlayerValue VALUES ('Demarai Gray',55000000);
INSERT INTO PlayerValue VALUES ('Danny Drinkwater',45000000);
INSERT INTO PlayerValue VALUES ('Ngolo Kante',120000000);
INSERT INTO PlayerValue VALUES ('Wilfred Ndidi',80000000);
INSERT INTO PlayerValue VALUES ('Ricardo Pereira',75000000);
INSERT INTO PlayerValue VALUES ('Wes Morgan',40000000);
INSERT INTO PlayerValue VALUES ('Wout Faes',50000000);
INSERT INTO PlayerValue VALUES ('Ben Chilwell',95000000);
INSERT INTO PlayerValue VALUES ('Kasper Schmeichel',85000000);
INSERT INTO PlayerValue VALUES ('Jonathon Walters',40000000);
INSERT INTO PlayerValue VALUES ('Peter Crouch',70000000);
INSERT INTO PlayerValue VALUES ('Matthew Etherington',45000000);
INSERT INTO PlayerValue VALUES ('Wilson Palacios',40000000);
INSERT INTO PlayerValue VALUES ('Steven Nzonzi',65000000);
INSERT INTO PlayerValue VALUES ('Charlie Adam',42000000);
INSERT INTO PlayerValue VALUES ('Erik Pieters',48000000);
INSERT INTO PlayerValue VALUES ('Ryan Shawcross',70000000);
INSERT INTO PlayerValue VALUES ('Robert Huth',65000000);
INSERT INTO PlayerValue VALUES ('Geoff Cameron',40000000);
INSERT INTO PlayerValue VALUES ('Asmir Begovic',80000000);
INSERT INTO PlayerValue VALUES ('Kevin Davies',50000000);
INSERT INTO PlayerValue VALUES ('Nicolas Anelka',95000000);
INSERT INTO PlayerValue VALUES ('El Hadji Diouf',60000000);
INSERT INTO PlayerValue VALUES ('Jay Jay Okocha',120000000);
INSERT INTO PlayerValue VALUES ('Kevin Nolan',55000000);
INSERT INTO PlayerValue VALUES ('Gudni Bergsson',45000000);
INSERT INTO PlayerValue VALUES ('Gary Cahill',80000000);
INSERT INTO PlayerValue VALUES ('Fernando Hierro',125000000);
INSERT INTO PlayerValue VALUES ('Wayne Rooney', 80000000);
INSERT INTO PlayerValue VALUES ('Paul Scholes', 40000000);
INSERT INTO PlayerValue VALUES ('Kobbie Mainoo', 50000000);
INSERT INTO PlayerValue VALUES ('Gary Neville', 30000000);
INSERT INTO PlayerValue VALUES ('Leny Yoro', 60000000);
INSERT INTO PlayerValue VALUES ('Patrice Evra', 35000000);
INSERT INTO PlayerValue VALUES ('David De Gea', 85000000);
INSERT INTO PlayerValue VALUES ('Cesar Azpilicueta', 25000000);
INSERT INTO PlayerValue VALUES ('John Terry', 60000000);
INSERT INTO PlayerValue VALUES ('David Luiz', 50000000);
INSERT INTO PlayerValue VALUES ('Ashley Cole', 30000000);
INSERT INTO PlayerValue VALUES ('Robert Sanchez', 45000000);
INSERT INTO PlayerValue VALUES ('Raheem Sterling', 75000000);
INSERT INTO PlayerValue VALUES ('Leroy Sane', 80000000);
INSERT INTO PlayerValue VALUES ('Kevin De Bruyne', 95000000);
INSERT INTO PlayerValue VALUES ('Yaya Toure', 70000000);
INSERT INTO PlayerValue VALUES ('Josko Gvardiol', 85000000);
INSERT INTO PlayerValue VALUES ('Ruben Dias', 90000000);
INSERT INTO PlayerValue VALUES ('Vincent Kompany', 65000000);
INSERT INTO PlayerValue VALUES ('Rico Lewis', 55000000);
INSERT INTO PlayerValue VALUES ('Gianluigi Donnarumma', 100000000);
INSERT INTO PlayerValue VALUES ('Leon Bailey', 55000000);
INSERT INTO PlayerValue VALUES ('Andre Viera Almeida', 190000000);
INSERT INTO PlayerValue VALUES ('Jack Grealish', 85000000);
INSERT INTO PlayerValue VALUES ('Youri Tielemans', 70000000);
INSERT INTO PlayerValue VALUES ('John McGinn', 60000000);
INSERT INTO PlayerValue VALUES ('Gareth Barry', 40000000);
INSERT INTO PlayerValue VALUES ('Micah Richards', 38000000);
INSERT INTO PlayerValue VALUES ('Tyrone Mings', 50000000);
INSERT INTO PlayerValue VALUES ('Ezri Konsa', 60000000);
INSERT INTO PlayerValue VALUES ('Lucas Digne', 58000000);
INSERT INTO PlayerValue VALUES ('Emiliano Martinez', 40000000);
INSERT INTO PlayerValue VALUES ('Tim Cahill', 45000000);
INSERT INTO PlayerValue VALUES ('Romelu Lukaku', 85000000);
INSERT INTO PlayerValue VALUES ('Steven Pienaar', 35000000);
INSERT INTO PlayerValue VALUES ('Mikel Arteta', 40000000);
INSERT INTO PlayerValue VALUES ('Marouane Fellaini', 38000000);
INSERT INTO PlayerValue VALUES ('Andrei Kanchelskis', 42000000);
INSERT INTO PlayerValue VALUES ('Seamus Coleman', 35000000);
INSERT INTO PlayerValue VALUES ('Phil Jagielka', 40000000);
INSERT INTO PlayerValue VALUES ('Joleon Lescott', 38000000);
INSERT INTO PlayerValue VALUES ('Leighton Baines', 45000000);
INSERT INTO PlayerValue VALUES ('Tim Howard', 40000000);
INSERT INTO PlayerValue VALUES ('Steve Morison', 15000000);
INSERT INTO PlayerValue VALUES ('Neil Harris', 12000000);
INSERT INTO PlayerValue VALUES ('Faizahn Jawed', 10000000);
INSERT INTO PlayerValue VALUES ('Billy Mitchell', 11000000);
INSERT INTO PlayerValue VALUES ('Jimmy Abdou', 12000000);
INSERT INTO PlayerValue VALUES ('Jed Wallace', 14000000);
INSERT INTO PlayerValue VALUES ('Robbie Ryan', 10000000);
INSERT INTO PlayerValue VALUES ('Shaun Hutchinson', 15000000);
INSERT INTO PlayerValue VALUES ('Jake Cooper', 16000000);
INSERT INTO PlayerValue VALUES ('Danny McNamara', 11000000);
INSERT INTO PlayerValue VALUES ('Bartosz Bialkowski', 12000000);
INSERT INTO PlayerValue VALUES ('Elliot Dixon', 40000000);
INSERT INTO PlayerValue VALUES ('Dominic Carter', 90000000);
INSERT INTO PlayerValue VALUES ('Paul Pogba', 70000000);
INSERT INTO PlayerValue VALUES ('Matthijs De Ligt', 90000000);
INSERT INTO PlayerValue VALUES ('Pablo Marin', 20000000);
INSERT INTO PlayerValue VALUES ('Alfie Hall', 18000000);
INSERT INTO PlayerValue VALUES ('Arjen Robben', 65000000);
INSERT INTO PlayerValue VALUES ('Moises Caicedo', 80000000);
INSERT INTO PlayerValue VALUES ('Ricardo Santos', 15000000);
INSERT INTO PlayerValue VALUES ('Ricardo Gardner', 16000000);
INSERT INTO PlayerValue VALUES ('Jussi Jaaskelainen', 20000000);

INSERT INTO Position VALUES ('Ashely Barnes', 'ST');
INSERT INTO Position VALUES ('Chris Wood', 'ST');
INSERT INTO Position VALUES ('Jamie Vardy', 'ST');
INSERT INTO Position VALUES ('Peter Crouch', 'ST');
INSERT INTO Position VALUES ('Nicholas Anelka', 'ST');
INSERT INTO Position VALUES ('Tim Cahill', 'ST');
INSERT INTO Position VALUES ('Romelu Lukaku', 'ST');
INSERT INTO Position VALUES ('Thierry Henry', 'ST');
INSERT INTO Position VALUES ('Darwin Nunez', 'ST');
INSERT INTO Position VALUES ('Harry Kane', 'ST');
INSERT INTO Position VALUES ('Erling Haaland', 'ST');
INSERT INTO Position VALUES ('Didier Drogba', 'ST');
INSERT INTO Position VALUES ('Steve Morison', 'ST');
INSERT INTO Position VALUES ('Neil Harris', 'ST');
INSERT INTO Position VALUES ('Wayne Rooney', 'ST');
INSERT INTO Position VALUES ('Elliot Dixon', 'ST');
INSERT INTO Position VALUES ('Andre Viera Almeida', 'ST');

INSERT INTO Position VALUES ('Bukayo Saka', 'RW');
INSERT INTO Position VALUES ('Mohamed Salah', 'RW');
INSERT INTO Position VALUES ('Gareth Bale', 'RW');
INSERT INTO Position VALUES ('Riyad Mahrez', 'RW');
INSERT INTO Position VALUES ('Kevin Davies', 'RW');
INSERT INTO Position VALUES ('Peter Jansen', 'RW');
INSERT INTO Position VALUES ('Archie Spike', 'RW');
INSERT INTO Position VALUES ('Arjen Robben', 'RW');
INSERT INTO Position VALUES ('Raheem Sterling', 'RW');
INSERT INTO Position VALUES ('Leon Bailey', 'RW');


INSERT INTO Position VALUES ('Andros Townsend', 'RM');
INSERT INTO Position VALUES ('Jonathon Walters', 'RM');
INSERT INTO Position VALUES ('Andrei Kanchelskis', 'RM');
INSERT INTO Position VALUES ('Jed Wallace', 'RM');

INSERT INTO Position VALUES ('Gabriel Martinelli', 'LW');
INSERT INTO Position VALUES ('Luis Diaz', 'LW');
INSERT INTO Position VALUES ('Heung Min Son', 'LW');
INSERT INTO Position VALUES ('Demairi Gray', 'LW');
INSERT INTO Position VALUES ('El Hadji Diouf', 'LW');
INSERT INTO Position VALUES ('Rory Slater', 'LW');
INSERT INTO Position VALUES ('Ozzy Sullivan', 'LW');
INSERT INTO Position VALUES ('Marcus Rashord', 'LW');
INSERT INTO Position VALUES ('Leroy Sane', 'LW');
INSERT INTO Position VALUES ('Jack Grealsih', 'LW');

INSERT INTO Position VALUES ('Dwight McNeil', 'LM');
INSERT INTO Position VALUES ('Matthew Etherington', 'LM');
INSERT INTO Position VALUES ('Faizahn Jawed', 'LM');
INSERT INTO Position VALUES ('Steven Pienaar', 'LM');

INSERT INTO Position VALUES ('Dennis Bergkamp', 'CAM');
INSERT INTO Position VALUES ('Florian Wirtz', 'CAM');
INSERT INTO Position VALUES ('James Maddison', 'CAM');
INSERT INTO Position VALUES ('Jay-Jay Okocha', 'CAM');
INSERT INTO Position VALUES ('Bruno Fernandes', 'CAM');
INSERT INTO Position VALUES ('Cole Palmer', 'CAM');
INSERT INTO Position VALUES ('Patrick French', 'CAM');
INSERT INTO Position VALUES ('Kevin De Bruyne', 'CAM');

INSERT INTO Position VALUES ('Martin Odegaard', 'CM');
INSERT INTO Position VALUES ('Mikel Merino', 'CM');
INSERT INTO Position VALUES ('Luka Modric', 'CM');
INSERT INTO Position VALUES ('Lucas Bergvall', 'CM');
INSERT INTO Position VALUES ('Jonjo Shelvey', 'CM');
INSERT INTO Position VALUES ('Sean Dyche', 'CM');
INSERT INTO Position VALUES ('Steven Gerrard', 'CM');
INSERT INTO Position VALUES ('Ryan Gravenberch', 'CM');
INSERT INTO Position VALUES ('Ngolo Kante', 'CM');
INSERT INTO Position VALUES ('Danny Drinkwater', 'CM');
INSERT INTO Position VALUES ('Wilfred Ndidi', 'CM');
INSERT INTO Position VALUES ('Charlie Adam', 'CM');
INSERT INTO Position VALUES ('Steven Nzonzi', 'CM');
INSERT INTO Position VALUES ('Wilson Palacios', 'CM');
INSERT INTO Position VALUES ('Kevin Nolan', 'CM');
INSERT INTO Position VALUES ('Mikel Arteta', 'CM');
INSERT INTO Position VALUES ('Marouanne Fellani', 'CM');
INSERT INTO Position VALUES ('Billy Mitchell', 'CM');
INSERT INTO Position VALUES ('Jimmy Abdou', 'CM');
INSERT INTO Position VALUES ('Rodri', 'CM');
INSERT INTO Position VALUES ('Paul Scholes', 'CM');
INSERT INTO Position VALUES ('Kobbie Mainoo', 'CM');
INSERT INTO Position VALUES ('Moises Caicedo', 'CM');
INSERT INTO Position VALUES ('Yaya Toure', 'CM');
INSERT INTO Position VALUES ('Dominic Carter', 'CM');
INSERT INTO Position VALUES ('Paul Pogba', 'CM');
INSERT INTO Position VALUES ('Youri Tielemans', 'CM');
INSERT INTO Position VALUES ('John McGinn', 'CM');
INSERT INTO Position VALUES ('Gareth Barry', 'CM');

INSERT INTO Position VALUES ('Ben White', 'RB');
INSERT INTO Position VALUES ('Jeremie Frimpong', 'RB');
INSERT INTO Position VALUES ('Pedro Porro', 'RB');
INSERT INTO Position VALUES ('Kyle Walker', 'RB');
INSERT INTO Position VALUES ('Ricardo Periera', 'RB');
INSERT INTO Position VALUES ('Erik Pieters', 'RB');
INSERT INTO Position VALUES ('Gudni Bergsson', 'RB');
INSERT INTO Position VALUES ('Seamus Coleman', 'RB');
INSERT INTO Position VALUES ('Danny McNamara', 'RB');
INSERT INTO Position VALUES ('Masmud Ibrahim','RB');
INSERT INTO Position VALUES ('Gary Neville', 'RB');
INSERT INTO Position VALUES ('Cesar Azpilicueta', 'RB');
INSERT INTO Position VALUES ('Rico Lewis', 'RB');
INSERT INTO Position VALUES ('Micah Richards', 'RB');

INSERT INTO Position VALUES ('Riccardo Calafiori', 'LB');
INSERT INTO Position VALUES ('Milos Kerkez', 'LB');
INSERT INTO Position VALUES ('Destiny Udogie', 'LB');
INSERT INTO Position VALUES ('Charlie Taylor', 'LB');
INSERT INTO Position VALUES ('Ben Chillwell', 'LB');
INSERT INTO Position VALUES ('Geoff Cameron', 'LB');
INSERT INTO Position VALUES ('Ricardo Gardner', 'LB');
INSERT INTO Position VALUES ('Leighton Baines', 'LB');
INSERT INTO Position VALUES ('Robbie Ryan', 'LB');
INSERT INTO Position VALUES ('Patrice Evra', 'LB');
INSERT INTO Position VALUES ('Ashley Cole', 'LB');
INSERT INTO Position VALUES ('Josko Gvardiol', 'LB');
INSERT INTO Position VALUES ('Pablo Marin', 'LB');
INSERT INTO Position VALUES ('Lucas Digne', 'LB');

INSERT INTO Position VALUES ('William Saliba', 'CB');
INSERT INTO Position VALUES ('Gabriel Magalhaes', 'CB');
INSERT INTO Position VALUES ('Virgil Van Dijk', 'CB');
INSERT INTO Position VALUES ('Jamie Carragher', 'CB');
INSERT INTO Position VALUES ('Harry Maguire', 'CB');
INSERT INTO Position VALUES ('Micky Van De Ven', 'CB');
INSERT INTO Position VALUES ('Jan Vertongen', 'CB');
INSERT INTO Position VALUES ('James Tarkowski', 'CB');
INSERT INTO Position VALUES ('Ben Mee', 'CB');
INSERT INTO Position VALUES ('Wes Morgan', 'CB');
INSERT INTO Position VALUES ('Wout Faes', 'CB');
INSERT INTO Position VALUES ('Ryan Shawcross', 'CB');
INSERT INTO Position VALUES ('Robert Huth', 'CB');
INSERT INTO Position VALUES ('Gary Cahil', 'CB');
INSERT INTO Position VALUES ('Ricardo Santos', 'CB');
INSERT INTO Position VALUES ('Fernando Hierro', 'CB');
INSERT INTO Position VALUES ('Phil Jagielka', 'CB');
INSERT INTO Position VALUES ('Joleon Lescott', 'CB');
INSERT INTO Position VALUES ('Shaun Hutchinson', 'CB');
INSERT INTO Position VALUES ('Jake Cooper', 'CB');
INSERT INTO Position VALUES ('Jake Potter', 'CB');
INSERT INTO Position VALUES ('Leny Yoro', 'CB');
INSERT INTO Position VALUES ('John Terry', 'CB');
INSERT INTO Position VALUES ('David Luiz', 'CB');
INSERT INTO Position VALUES ('Ruben Dias', 'CB');
INSERT INTO Position VALUES ('Vincent Kompany', 'CB');
INSERT INTO Position VALUES ('Matthijs De Ligt', 'CB');
INSERT INTO Position VALUES ('Tyrone Mings', 'CB');
INSERT INTO Position VALUES ('Ezri Konza', 'CB');

INSERT INTO Position VALUES ('David Raya', 'GK');
INSERT INTO Position VALUES ('Alisson Becker', 'GK');
INSERT INTO Position VALUES ('Guglielmo Vicario', 'GK');
INSERT INTO Position VALUES ('Nick Pope', 'GK');
INSERT INTO Position VALUES ('Kasper Schmeichel', 'GK');
INSERT INTO Position VALUES ('Asmir Begovic', 'GK');
INSERT INTO Position VALUES ('Jussi Jaaskelainen', 'GK');
INSERT INTO Position VALUES ('Tim Howard', 'GK');
INSERT INTO Position VALUES ('Bartosk Bialkowski', 'GK');
INSERT INTO Position VALUES ('David De Gea', 'GK');
INSERT INTO Position VALUES ('Robert Sanchez', 'GK');
INSERT INTO Position VALUES ('Gianluigi Donnarumma', 'GK');
INSERT INTO Position VALUES ('Alfie Hall', 'GK');
INSERT INTO Position VALUES ('Emiliano Martinez', 'GK');



--INSERT INTO Player VALUES ('Liam Cartwright', 22, 87);
--INSERT INTO Player VALUES ('Ezekiel Mensah', 24, 86);
--INSERT INTO Player VALUES ('Carlos Mendieta', 25, 88);
--INSERT INTO Player VALUES ('Dmitri Volkov', 23, 89);
--INSERT INTO Player VALUES ('Tariq Al-Fahad', 21, 85);
--INSERT INTO Player VALUES ('Noah Bianchi', 26, 90);
--INSERT INTO Player VALUES ('Felix Morgenstern', 22, 88);



--INSERT INTO PlayerValue VALUES ('Liam Cartwright', 85000000);
--INSERT INTO PlayerValue VALUES ('Ezekiel Mensah', 80000000);
--INSERT INTO PlayerValue VALUES ('Carlos Mendieta', 95000000);
--INSERT INTO PlayerValue VALUES ('Dmitri Volkov', 110000000);
--INSERT INTO PlayerValue VALUES ('Tariq Al-Fahad', 75000000);
--INSERT INTO PlayerValue VALUES ('Noah Bianchi', 120000000);
--INSERT INTO PlayerValue VALUES ('Felix Morgenstern', 100000000);

--Delete all filler players when all other players are added


INSERT INTO Player VALUES ('Liam Cartwright', 22, 87);
INSERT INTO Player VALUES ('Ezekiel Mensah', 24, 86);
INSERT INTO Player VALUES ('Carlos Mendieta', 25, 88);
INSERT INTO Player VALUES ('Dmitri Volkov', 23, 89);
INSERT INTO Player VALUES ('Tariq Al-Fahad', 21, 85);
INSERT INTO Player VALUES ('Noah Bianchi', 26, 90);
INSERT INTO Player VALUES ('Felix Morgenstern', 22, 88);



INSERT INTO PlayerValue VALUES ('Liam Cartwright', 85000000);
INSERT INTO PlayerValue VALUES ('Ezekiel Mensah', 80000000);
INSERT INTO PlayerValue VALUES ('Carlos Mendieta', 95000000);
INSERT INTO PlayerValue VALUES ('Dmitri Volkov', 110000000);
INSERT INTO PlayerValue VALUES ('Tariq Al-Fahad', 75000000);
INSERT INTO PlayerValue VALUES ('Noah Bianchi', 120000000);
INSERT INTO PlayerValue VALUES ('Felix Morgenstern', 100000000);




