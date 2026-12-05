public class Solution {
    public string ResultingString(string s) {
        var st = new System.Text.StringBuilder();
        foreach (char c in s) {
            if (st.Length > 0) {
                int d = System.Math.Abs(st[st.Length - 1] - c);
                if (d == 1 || d == 25) {
                    st.Length -= 1;
                    continue;
                }
            }
            st.Append(c);
        }
        return st.ToString();
    }
}
