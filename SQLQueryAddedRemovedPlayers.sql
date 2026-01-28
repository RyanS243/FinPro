INSERT INTO Player (PlayerName, PlayerAge, PlayerRating) VALUES

('Ushaan Naidu', 18, 82),
('Tim Cahill', 30, 85),
('Romelu Lukaku', 28, 86),
('Steven Pienaar', 29, 82),
('Mikel Arteta', 29, 84),
('Marouane Fellaini', 28, 83),
('Andrei Kanchelskis', 30, 84),
('Seamus Coleman', 30, 83),
('Phil Jagielka', 31, 84),
('Joleon Lescott', 30, 83),
('Leighton Baines', 30, 85),
('Tim Howard', 32, 84),
('Steve Morison', 30, 78),
('Neil Harris', 32, 79),
('Faizahn Jawed', 24, 76),
('Billy Mitchell', 23, 77),
('Jimmy Abdou', 31, 78),
('Jed Wallace', 27, 79),
('Robbie Ryan', 29, 76),
('Shaun Hutchinson', 30, 78),
('Jake Cooper', 26, 79),
('Danny McNamara', 24, 77),
('Bartosz Bialkowski', 32, 80),
('Elliot Dixon', 22, 82),
('Dominic Carter', 21, 81),
('Paul Pogba', 28, 85),
('Matthijs de Ligt', 24, 86),
('Pablo Marin', 23, 83),
('Alfie Hall', 24, 88),
('Arjen Robben', 30, 87),
('Moises Caicedo', 23, 84),
('Ricardo Santos', 26, 78),
('Ricardo Gardner', 29, 79),
('Jussi Jaaskelainen', 32, 82);

INSERT INTO Teams (TeamName, PlayerName) VALUES

('Chelsea', 'Ushaan Naidu'),
('Everton', 'Tim Cahill'),
('Everton', 'Romelu Lukaku'),
('Everton', 'Steven Pienaar'),
('Everton', 'Mikel Arteta'),
('Everton', 'Marouane Fellaini'),
('Everton', 'Andrei Kanchelskis'),
('Everton', 'Seamus Coleman'),
('Everton', 'Phil Jagielka'),
('Everton', 'Joleon Lescott'),
('Everton', 'Leighton Baines'),
('Everton', 'Tim Howard');

-- Millwall
INSERT INTO Teams (TeamName, PlayerName) VALUES
('Millwall', 'Steve Morison'),
('Millwall', 'Neil Harris'),
('Millwall', 'Faizahn Jawed'),
('Millwall', 'Billy Mitchell'),
('Millwall', 'Jimmy Abdou'),
('Millwall', 'Jed Wallace'),
('Millwall', 'Robbie Ryan'),
('Millwall', 'Shaun Hutchinson'),
('Millwall', 'Jake Cooper'),
('Millwall', 'Danny McNamara'),
('Millwall', 'Bartosz Bialkowski');

--Kingston FC
INSERT INTO Teams (TeamName, PlayerName) VALUES
('Kingston FC', 'Elliot Dixon'),
('Kingston FC', 'Dominic Carter'),
('Kingston FC', 'Paul Pogba'),
('Kingston FC', 'Matthis De Ligt'),
('Kingston FC', 'Pablo Marin'),
('Kingston FC', 'Alfie Hall');

INSERT INTO Teams (TeamName, PlayerName) VALUES
('Chelsea', 'Arjen Robben'),
('Chelsea', 'Moises Caicedo');
INSERT INTO Teams (TeamName, PlayerName) VALUES
('Bolton Wanderers', 'Ricardo Santos'),
('Bolton Wanderers', 'Ricardo Gardner'),
('Bolton Wanderers', 'Jussi Jaaskelainen');

-- Everton players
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

-- Millwall players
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

-- Kingston FC additional players
INSERT INTO PlayerValue VALUES ('Elliot Dixon', 40000000);
INSERT INTO PlayerValue VALUES ('Dominic Carter', 90000000);
INSERT INTO PlayerValue VALUES ('Paul Pogba', 70000000);
INSERT INTO PlayerValue VALUES ('Matthijs De Ligt', 90000000);
INSERT INTO PlayerValue VALUES ('Pablo Marin', 20000000);
INSERT INTO PlayerValue VALUES ('Alfie Hall', 18000000);

-- Chelsea additional players
INSERT INTO PlayerValue VALUES ('Arjen Robben', 65000000);
INSERT INTO PlayerValue VALUES ('Moises Caicedo', 80000000);
INSERT INTO PlayerValue VALUES ('Ushaan Naidu', 67000000);

-- Bolton Wanderers additional players
INSERT INTO PlayerValue VALUES ('Ricardo Santos', 15000000);
INSERT INTO PlayerValue VALUES ('Ricardo Gardner', 16000000);
INSERT INTO PlayerValue VALUES ('Jussi Jaaskelainen', 20000000);

INSERT INTO Position VALUES ('Ushaan Naidu', 'CM');


select *
from Teams
WHERE TeamName = 'Tottenham'

UPDATE Teams
Set TeamName = 'Tottenham'
Where PlayerName = 'Gareth Bale'

