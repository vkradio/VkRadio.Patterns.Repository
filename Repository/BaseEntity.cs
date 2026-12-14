namespace VkRadio.Patterns.Repository;

public abstract class BaseEntity : IEquatable<BaseEntity>
{
    private int? _requestedHashCode;

    private Guid _id;

    public virtual Guid Id { get => _id; protected set => _id = value; }

    public bool IsTransient() => Id == default;

    public override bool Equals(object? obj)
    {
        if (!(obj is BaseEntity))
        {
            return false;
        }

        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (GetType() != obj.GetType())
        {
            return false;
        }

        BaseEntity item = (BaseEntity)obj;

        if (item.IsTransient() || IsTransient())
        {
            return false;
        }
        else
        {
            return item.Id == this.Id;
        }
    }

    public bool Equals(BaseEntity? other) => Equals(other as object);

    public override int GetHashCode()
    {
        if (!IsTransient())
        {
            if (!_requestedHashCode.HasValue)
            {
                _requestedHashCode = Id.GetHashCode() ^ 31;
            }

            return _requestedHashCode.Value;
        }
        else
        {
            return base.GetHashCode();
        }
    }

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (Equals(left, null))
        {
            return Equals(right, null);
        }
        else
        {
            return left.Equals(right);
        }
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !(left == right);
}
