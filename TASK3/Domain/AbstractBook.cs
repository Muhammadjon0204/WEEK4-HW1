using System;

namespace Domain;

public abstract class AbstarctBook 
{

    private string _Title ;
    private string _Author;

     public string Title
    {
        get
        {
            return _Title;
        }
        set
        {
            _Title=value;
        }
    }
    public string Author
    {
        get
        {
            return _Author;
        }
        set
        {
            _Author=value;
        }
    }
    public string GetTitle()
    {
        return _Title;
    }
    public string GetAuthor()
    {
        return _Author;
    }
    public void SetTitle(string title)
    {
        _Title = title;
    }
    public void SetAuthor(string author)
    {
        _Author = author;
    }

}
