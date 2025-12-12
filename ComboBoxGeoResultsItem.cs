namespace Meteoro
{
    public class ComboBoxGeoResultsItem
    {
        public string Text { get; }
        public object Value { get; }
        public ComboBoxGeoResultsItem(string text, object value)
        {
            Text = text;
            Value = value;

        } // ComboBoxGeoResultsItem

        public override string ToString()
        {
            return Text;

        } // ToString

    } // ComboBoxGeoResultsItem

} // namespace Meteoro