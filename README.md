# Sudoku-omega

 ## Features
- Solves a variety of sudoku puzzles .
- Supports input of Sudoku puzzles through the console or through an input file.
- Displays the solved puzzle , indicates if the board is unsolveable or if the input is not correct.
- Easy-to-use console UI to guide the user in inserting inputs for sudoku boards.

 ## Getting Started
 To get started with using the Sudoku solver, follow these steps:
 
1. Clone the repository to your local machine.
2. Open the solution in your preferred IDE (e.g., Visual Studio).
3. Build the solution to ensure all dependencies are installed.
4. Run the application.
5. choose to insert input for sudoku boards through the cli or through an input file (set up input file correctly according to the instructions in the cli)
6. if chosen to insert input through a file , press 'c' to continue after correctly setting up the input file .
7. if chosen to insert input through the cli , enter the minimun value wanted for your board ( 1 for standart boards)
then enter the full sudoku riddle in a one line string format , use the character one before your minValue character in the ascii table for empty tiles representations.
8. see the results of your input in the cli \ OutPut.txt file according to your choise.

## Algorithm
The main algorythm of the project is a backtracking recursive 
algorythm that iterates through the tiles of the board trying to guess their correct value.
the algorythm has a rule - based stracture helping it to guess the right value for each tile more times.
the algorythm saves the possible values of each tile (according to the rules of sudoku) and changes them
after each operation to make the solving process make logical progress in each iteration.
each iteration the solving process will try to find the empty tile with the least possible values on the board and
place a value on it (out of its possible values collection)
then it will update all its related tiles (row , col ,block ) by updating their possible values collections to not 
have the updated value .
the solving process will then try to make a recursive call and return true if the recursive call returns true (the board was solved)
if the call returns false the algorytm will return the possible values collections of the related tiles back to their original state ,
return the tile's value to be empty and then try another value out of its possible values.
if a tile has no possible values at a given iteration it means that there was a mistake somewhere in past iteration ,
the process returns false and causes a backtrack.
in a case where all the possibilitys run out in the first tile (the one that the solver started from in the first iteration)
the solving process will return an exception and a message indicating the given board is unsolveable.

## bibliography and sources of information I used in the project
https://norvig.com/sudoku.html
https://chat.openai.com/
https://www.csc.kth.se/utbildning/kandidatexjobb/datateknik/2012/rapport/berggren_patrik_OCH_nilsson_david_K12011.pdf

## Log 

* day 1 : started thinking about which algorythm to use , stunmbled uppon the reqursive backtracking algorytm for solving a soduko in geeksforgeeks
 asked chatGPT to check how efficient it is compared to other algorytms , response was that it is indeed a quite efficient solution but
 I thought to myself that it could be a lot better if some real sudoku logic was added to it.
 I  thought about making the program update the possible values each tile can have in any given iteration of the reqursive loop when it tries to insert a value
 and iterate through those values for each tile instead of iterating through all of the random possible values for each tile on the board.
 I figured I should create a tile , board  and a solver class while trying to keep the program as generic and customizable as i can 
 (in terms of board size , board values etc....) and thats what i was going on when i started to code.

* day 2 : started coding process , I thought to myself that i want to make the program iterface based for possibilities of adding different kinds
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

* day 5 - 6 : on day 5 I was on my last try of including advanced game strategies into the solving process Iv'e even had the methods themselves ready ( for naked singles and naked pairs ) but every try that I did
  on including them ended up speeding up the solution of some boards while really slowing down the solution time of others , I also tought to myself that if I manage to include the search for singles and pairs inside
  the updating method ( the method for updating possible values of related tiles on the board after inserting a new value into a tile ) then it will be complete as this method will run anyway each time a value is placed
  so the worst that can happen is that the strategies will just not help at all and the solving time stays the same , however I did not succeed in doing this , I figured out that even If i find some singles or pairs
  in the updating method , I will need to call the method inside itself to update the possibilitys of the relatives of the found singles and pairs , this would create a very problematic situation as I need to save all of
  the changes I do in each tile that I do it for returning the board to its former state if I the solving method makes a mistake and has to backtrack , I figured this could be kinda solved if instead of returning the board to its
  former state using a method I could have a Stack of board copys and just return to the former copy each backtrack , However some friends of mine who work with this approach encountered problems simillar to mine And I Would have to
  change a big part of the algorythm for an implementation that might not help .
  I noticed how in contrast of the implementation tries for advanced solving methods in my program , whenever I made a change to optimize the backtracking solution itself (which is only based by the simple rule system of sudoku )
  all of the boards were solved faster with no mixed affects , I decided I will try to vastly improve the backtracking algo to the point where I dont see any possibly optimizations that can be added and see what I'll do from there
  (if i try to implement the advanced solving methods again or not. ) , the main problem I had is that a 25x25 board with only 1 value in it would take ages to solve (0 or 2 values and above will be solved super fast ) , I tried
  lots of different and random stuff to make the algorytm faster .
  then I was chating with a friend on discord on this issue and we somehow came up with an idea with some logic to it but not very much but I though to myself that i might as well try it .
  the idea was that instead of jumping to the tile with the least possibilitys each time , we jump to it once and then jump to the one with the least possibilitys out of his related tiles , the scanning and searching process for the
  tile should be quicker and We though that it is logical as the solving process would kinda try to fill a certain region on the board before continuing to another , the logic is not complete in my mind as
  we wont always be iterating over the tile with the least possibilitys and not even stay in the exact same region of the board each time but only kind of in the same region , however it worked , it somehow did
  and the 25x25 board with only 1 value (asside from 0's ) would now solve in under 50 mil , some boards solutions were a little slowed by this optimization but not that much and overall all of them
  were solved in under a second so i decided to keep it , I might try to make the logic more refined and maybe even make the solver better but hopefully im almost finished and will probably not include the
  advanced solving methods I had no luck with unless I come up with a solution to include them in the existing methods and avoid double or even triple iteration over the board ..... :)
  In day 6 I made some small changed to my main program code , not very significant or relevant to talk about , and I also preety much completed the documentation phase , now Im left with maybe refining the algo some more and the
  unitest phase.
* day 7-8 :on day 7 I finished making my Nunit test project with a total of about 20 tests , was a preety straightforward process , Also about the thing about iterating through a tiles related tiles to find the
  tile with the minimun value ( the next tile for iteration ) , it appears it's only needed for cases like the 25x25 board with only one value in it , for other cases it just slows things down and somethimes alot ,
  so i made it work only on a certain condition.
  day 8 I added the UI class and UIController class for seperating the UI process and the solving process it triggers , resulted in a preety clean flow of code in my opinion and i liked this addition , after that
  can preety much say the project is finished , *update : figured out that iterating through a tiles relatives is only helpful when a board has more than one solution , added a small change in the logic
  to fit that idea , a board has more than one solution if the first state of the board when it is given has less unique values than its (dimensions - 1) - that will be less than 8 unique values for a 9x9 board .
  Finished for real this time .
