using System;

public class Observable<T>
{
	private T _value;

	public T value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!object.Equals(value, _value))
			{
				_value = value;
				if (valueChanged != null)
				{
					valueChanged();
				}
			}
		}
	}

	public event Action valueChanged;

	public Observable(T initValue)
	{
		_value = initValue;
	}
}
