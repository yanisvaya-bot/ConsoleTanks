using System;
using System.Collections.Generic;
using System.Text;
using Tanks.Core;
using Tanks.Entities;
using Tanks.States;

namespace Tanks
{
    public class TanksGameLogic : BaseGameLogic
    {
        private GameplayState gameplayState;
        private BaseGameState currentState;
        private int currentLevel = 1;
        private bool gameStarted = false;
        private bool isGameOver = false;
        private bool showingLevelMessage = false;
        private bool gameWon = false;

        public TanksGameLogic(ConsoleRenderer renderer)
        {
            currentState = new ShowTextState(
                "TANKS GAME",
                "Press SPACE to start...",
                999f
            );
        }

        public override void OnArrowDown()
        {
            if (currentState is GameplayState && gameplayState.player.IsAlive)
                gameplayState.player.TryMove(Tank.Direction.Down);
        }

        public override void OnArrowLeft()
        {
            if (currentState is GameplayState && gameplayState.player.IsAlive)
                gameplayState.player.TryMove(Tank.Direction.Left);
        }

        public override void OnArrowRight()
        {
            if (currentState is GameplayState && gameplayState.player.IsAlive)
                gameplayState.player.TryMove(Tank.Direction.Right);
        }

        public override void OnArrowUp()
        {
            if (currentState is GameplayState && gameplayState.player.IsAlive)
                gameplayState.player.TryMove(Tank.Direction.Up);
        }

        public override void OnAction()
        {
            // СТАРТ ИГРЫ
            if (!gameStarted && currentState is ShowTextState)
            {
                gameStarted = true;
                isGameOver = false;
                gameWon = false;
                currentLevel = 1;
                gameplayState = new GameplayState(currentLevel);
                currentState = gameplayState;
                return;
            }

            // GAME OVER → РЕСТАРТ
            if (isGameOver && currentState is GameplayState && gameplayState.ShowGameOverScreen())
            {
                isGameOver = false;
                gameStarted = true;
                gameWon = false;
                currentLevel = 1;
                gameplayState = new GameplayState(currentLevel);
                currentState = gameplayState;
                return;
            }

            // В ИГРЕ → ВЫСТРЕЛ
            if (currentState is GameplayState && gameplayState.player.IsAlive)
            {
                gameplayState.player.Shoot();
            }
        }

        public override void Update(float deltaTime)
        {
            currentState.Update(deltaTime);

            if (currentState.IsDone())
            {
                if (showingLevelMessage && currentState is ShowTextState)
                {
                    showingLevelMessage = false;
                    gameplayState = new GameplayState(currentLevel);
                    currentState = gameplayState;
                    return;
                }

                if (currentState == gameplayState)
                {
                    if (gameplayState.IsWin())
                    {
                        currentLevel++;

                        if (currentLevel > 5)
                        {
                            gameWon = true;
                            currentState = new ShowTextState(
                                "YOU WIN!",
                                "Congratulations! You completed all 5 levels!",
                                5f
                            );
                            return;
                        }

                        showingLevelMessage = true;
                        currentState = new ShowTextState(
                            $"LEVEL {currentLevel}",
                            $"Get ready!",
                            2f
                        );
                    }
                    else if (gameplayState.IsGameOver())
                    {
                        isGameOver = true;
                    }
                }

                if (gameWon && currentState is ShowTextState && currentState.IsDone())
                {
                    gameWon = false;
                    gameStarted = false;
                    currentLevel = 1;
                    currentState = new ShowTextState(
                        "TANKS GAME",
                        "Press SPACE to start...",
                        999f
                    );
                }
            }
        }

        public override void Draw(ConsoleRenderer renderer)
        {
            currentState.Draw(renderer);
        }

        public void GotoGameplay()
        {
            if (gameplayState != null)
            {
                gameplayState.Reset();
                currentState = gameplayState;
            }
        }
    }
}
