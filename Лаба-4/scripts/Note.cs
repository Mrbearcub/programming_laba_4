using Godot;
using System;

[GlobalClass]
public partial class Note : StaticBody3D, IReadable, ICollectible
{
	[Export]
	private CanvasLayer canvasLayer;
	[Export]
	private string Text;
	private bool isOpen = false;
	private RichTextLabel richTextLabel;
	
	public override void _Ready()
    {
        richTextLabel = GetNode<RichTextLabel>("CanvasLayer/RichTextLabel");
		richTextLabel.Text = Text;
    }
	public void Interact()
	{
		if (!isOpen)
		{
			OpenUIRead();
	
		}
		else
		{
			CloseUIRead();
		}
		isOpen = !isOpen;
	}
	public void OpenUIRead()
	{
		canvasLayer.Visible = true;
	}
	public void CloseUIRead()
	{
		canvasLayer.Visible = false;
		CollectToInventory();
	}

	public void CollectToInventory()
	{
		QueueFree();
	}
}
