namespace Before6AM
{
	public interface IInteractable
	{
		string GetPrompt(ToolType activeTool);
		bool CanInteract(ToolType activeTool);
		void Interact(ToolType activeTool);
	}
}