# Sudoku-omega
 
log :

*day 1 : started thinking about which algorythm to use , stunmbled uppon the reqursive backtracking algorytm for solving a soduko in geeksforgeeks
 asked chatGPT to check how efficient it is compared to other algorytms , response was that it is indeed a quite efficient solution but
 I thought to myself that it could be a lot better if some real sudoku logic was added to it.
 I  thought about making the program update the possible values each tile can have in any given iteration of the reqursive loop when it tries to insert a value
 and iterate through those values for each tile instead of iterating through all of the random possible values for each tile on the board.
 I figured I should create a tile , board  and a solver class while trying to keep the program as generic and customizable as i can 
 (in terms of board size , board values etc....) and thats what i was going on when i started to code.

*day 2 : started coding process , I thought to myself that i want to make the program iterface based for possibilities of adding different kinds
 of boards , board tiles and solvers for the different boards , i thought i would first finish the algorythm of the task that was given , 
 solving a regular square board of characters and then add the interfaces to make the project more generic .
 while coding i managed to create a working algorytm but without updating the possible values for each tile , but instead only update them once 
 according to the first given state of the board according to input , it worked but it was quite slow for a 16x16 board taking almost 6 seconds to solve it, 
 I though that i wanted to make it solve the 16x16 board in less then a second and maybe even a 25x25 board , I started by trying the method of updating the
 possible values for each tile affected by a value change in an iteration but a problem came up , I tried making the updating possible values method
 throw an exception when a value change of a tile causes a tile that is connect to it (row , col , subSquare) have 0 possible outcomes and catch this exception in
 the iteration , restore the possible values changed by the update method and then return false to cause a backtrack , however this method has an unknown problem in 
 it (atleast unknown to me) and not valid board inputs are returning an exception sayinh they are unsolveable , a lot of work needs to be done on that
 I also inted to make the reqursive iteration loop go to the tile with least possible values each time instead of starting at the beginning , but that will come 
 after i manage to fix my current issue , after this main algorythm is done i will go ahead to making the program interface based and hopefully finish the 
 assignment.
* day 3 - finished the stracture of the project , project is mainly interface based and files are seperated to folders
  only thing left for me is to make the algorytm better and better , i currently believe i fixed the updating problem in the recursive loop
  the solving process is faster however not enough , i also made it so the loop would always look for the tile with the least possible values each
  time instead of running from top to down , after this change a problem came up and the 16x16 board isnt solving for me anymore , my main goal now
  is to find the issue here and then continue to improve the algo from there by adding more and more actual logical sudoku strategies to the loop .

* day 4 - fixed the issue i was facing , apperantly it was in the updating method again..... , my though process was that each time I place a tile I update 
all the possible values of the tiles that were affected by the change ( remove the updated value from the possiblitys of the tiles in the same row , col , block as
the tile that i updated ) and then make a recusive call , if it returns false it means the value that was inserted was a mistake so i retrieve all the possibilitys i deleted
from the affected tiles and return the tiles value to the 'emptyTile' value , the problem was that i did not differentiate between tiles that actually had the wrong updated as a possibility before
i tried to remove it from his possibilitys ( I thought to myseld that the Remove method on the possibilitys set would do nothing anyway if the value isnt there ) , but then when i was retrieving
the value to the affected tile's possibilitys I was also "returning" it to tiles that didnt have the value as a possibility in the first place , that made my program crash / solve the board very very slow ,
currently after fixing this issue my plan managed to solve a 16x16 board in about 10 milisecs or even down to 2 milisecs sometimes , my main goal now is to keep optimizing the solving process and add
more and more game logic method to remove possibilitys and shorted the search of the recursive algo , then hopefully be ably to solve a 25x25 in less then a sec as well .
