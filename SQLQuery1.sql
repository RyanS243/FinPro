CREATE TABLE Player
(
PlayerName VARCHAR (25) PRIMARY KEY,
PlayerAge INT,
PlayerRating int,
);

CREATE TABLE Teams
(
TeamName VARCHAR (25),
PlayerName VARCHAR (25),
PRIMARY KEY (TeamName, PlayerName),
FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
);

CREATE TABLE PlayerValue
(
PlayerName VARCHAR (25),
MarketValue INT,
PRIMARY KEY (PlayerName, MarketValue),
FOREIGN KEY (PlayerName) REFERENCES Player (PlayerName)
);

INSERT INTO Player VALUES ('Cole Palmer',22,86 );

INSERT INTO Player VALUES ('Bruno Fernandes',30, 88);

INSERT INTO Player VALUES ('Marcus Rashford', 27, 83);

INSERT INTO Player VALUES ('Erling Haaland', 24, 90); 

INSERT INTO Player VALUES ('Didier Drogba', 32, 86);

INSERT INTO Player VALUES ('Harry Maguire', 32, 82);

INSERT INTO Player VALUES ('Rodri', 28, 87);

INSERT INTO Player VALUES ('Peter Jansen', 26, 94);

INSERT INTO Player VALUES ('Jake Potter', 29, 89);

INSERT INTO Player VALUES ('Masmud Ibrahim', 24, 88);

INSERT INTO Player VALUES ('Patrick French', 23, 92);

INSERT INTO Player VALUES ('Rory Slater', 17, 82);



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



INSERT INTO PlayerValue VALUES ('Cole Palmer', 80000000);

INSERT INTO PlayerValue VALUES ('Bruno Fernandes', 70000000);

INSERT INTO PlayerValue VALUES ('Marcus Rashford', 45000000);

INSERT INTO PlayerValue VALUES ('Erling Haaland', 120000000);

INSERT INTO PlayerValue VALUES ('Didier Drogba', 37500000);

INSERT INTO PlayerValue VALUES ('Harry Maguire', 25000000);

INSERT INTO PlayerValue VALUES ('Rodri', 90000000);

INSERT INTO PlayerValue VALUES ('Peter Jansen', 135000000);

INSERT INTO PlayerValue VALUES ('Jake Potter', 75000000);

INSERT INTO PlayerValue VALUES ('Masmud Ibrahim', 90000000);

INSERT INTO PlayerValue VALUES ('Patrick French', 150000000);

INSERT INTO PlayerValue VALUES ('Rory Slater', 20000000);