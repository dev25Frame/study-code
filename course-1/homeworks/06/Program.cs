using System;

var m1 = new Movie();
var m2 = new Movie("film", "The Matrix", "science-fiction", 9.62);
var m3 = new Movie("Anime", "Attack on Titan", "Horror, Epic", 9.58);

m1.PrintInfo();
m2.PrintInfo();
m3.PrintInfo();


var kettle = new Kettle();
kettle.Name = "Redmond";
kettle.TurnOn();
kettle.Boil();

var toaster = new Toaster();
toaster.Name = "Philips";
toaster.TurnOn();
toaster.Toast();

var k = new Kettle();
var t = new Toaster();

k.Beep();
t.Beep();