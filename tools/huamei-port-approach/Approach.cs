public static class Approach
{
    public static (int X,int Y)[] Choose(int x,int y,int px,int py,int bearing,int wind,bool? force=null)
    {
        int relative=(bearing-wind)&255;
        bool bend=force ?? (relative>=96 && relative<=160);
        if (!bend) return [];
        int dx=x-px,dy=y-py,side=dy>=0 ? 1 : -1;
        return [(px+dx/2+side*85,py+dy/2-side*32),
                (px+dx/2,py+dy/8)];
    }
}
