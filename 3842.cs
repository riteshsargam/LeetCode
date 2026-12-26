public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        bool[] status = new bool[101];

        foreach(var b in bulbs)
        {
            status[b]=!status[b];
        }

        var r = new List<int>();
        for(int i=1;i<status.Length;i++)
        {
            if(status[i])
                r.Add(i);
        }

        return r;
    }
}
