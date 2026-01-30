using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public enum GameState { Waiting, Entering, Investigation, Decision, Exiting, Result }

	public GameState currentState;

	void Start()
	{
		ChangeState(GameState.Waiting);
	}

	public void ChangeState(GameState newState)
	{
		currentState = newState;
		switch (newState)
		{
			case GameState.Waiting: HandleWaiting(); break;
			case GameState.Entering: HandleEntering(); break;
			case GameState.Investigation: HandleInvestigation(); break;
		}
	}

	private void HandleInvestigation()
	{
		throw new NotImplementedException();
	}

	private void HandleEntering()
	{
		throw new NotImplementedException();
	}

	private void HandleWaiting()
	{
		throw new NotImplementedException();
	}
}