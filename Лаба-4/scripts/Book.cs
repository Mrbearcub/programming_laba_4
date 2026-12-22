using Godot;
using System;

[GlobalClass]
public partial class Book : StaticBody3D, IReadable
{
	[Export]
	private CanvasLayer canvasLayer;
	private bool isOpen = false;
	private RichTextLabel richTextLabel;
	[Export]
	private string Text;

	public override void _Ready()
    {
        richTextLabel = GetNode<RichTextLabel>("CanvasLayer/RichTextLabel");
		richTextLabel.Text = Text;
    }
	public virtual void Interact()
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
	}
}
