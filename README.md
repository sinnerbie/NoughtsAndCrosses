# NoughtsAndCrosses

## Dec 07 2026
I finished a simple 2 player version of Noughts and Crosses that marks the 3 connected squares that led to a player winning or losing.

## Dec 11 2026
After an arduous attempt to create a MiniMax algorithm, I ended up making a BFS algorithm, that while can technically play noughts and crosses, doesn't play very well. The BFS algorithm prioritizes the path with the fewest nodes(turns) and does not take in to account what move the player is likely to take.  
While this creates a version of the game that seems to be against an AI opponent, it's not one that is capable of winning. As a result I must further investigate how MiniMax algorithms work in order to actually create one.  
Back to the drawring board I guess.

## Dec 15 2026
Created a new MiniMax algorithm that while capable of anticipating and blocking the player's attempts to win, has a significant blind spot that I don't understand. If the player is about to win by placing a O on the third row or collumn, the algorithm doesn't block it allowing the player to win.

## Dec 16 2026
After changing the method for checking the win condition of the board the MiniMax algorithm now works as an undefeatable opponent. However as it seems to be a relatively simple algorithm to implement, I would like to further explore it's application, and implement it into a digital chess game :], which will be especially interesting as I do not understand how to play chess! :D
