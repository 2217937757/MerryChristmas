using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.IO;
class Pine:FrameworkElement{
 bool on=true; double time,level=1,burst=10; Geometry title;
 void toggle(){on=!on;burst=0;}
 void tick(){time+=.04;burst+=.04;level=Math.Max(0,Math.Min(1,level+(on?.115:-.115)));InvalidateVisual();}
 void shine(double x,double y,double r){d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new ScaleTransform(r,r));path("M0,-1 Q.08,-.1 .76,0 Q.08,.1 0,1 Q-.08,.1 -.76,0 Q-.08,-.1 0,-1Z",B("fff5bf"));d.Pop();d.Pop();}
 void heading(){if(title==null){var group=new GeometryGroup{FillRule=FillRule.Nonzero};for(int i=0;i<4;i++){var t=new FormattedText("圣诞快乐"[i].ToString(),System.Globalization.CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,new Typeface(new FontFamily("KaiTi, Microsoft YaHei"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),34,Brushes.White);group.Children.Add(t.BuildGeometry(P(46+i*38,5+(i==0||i==3?4:0))));}title=group;title.Freeze();}
 var outline=new Pen(B("ed163e37"),3.5){LineJoin=PenLineJoin.Round};d.DrawGeometry(G("fffde4","ffcb69"),outline,title);d.DrawGeometry(G("fffde4","ffcb69"),null,title);
 for(int i=-1;i<=1;i+=2){double x=120+i*87;halo(x,29,12,"ffc55b");shine(x,29,7+2*Math.Sin(time*3+i));shine(x+i*9,20,3);}}
  bool snow=true, glow=true;
 static Color C(string s){return (Color)ColorConverter.ConvertFromString("#"+s);}
 static Brush B(string s){return new SolidColorBrush(C(s));}
 static Brush G(string s,string t){return new LinearGradientBrush(C(s),C(t),70);}
 static Point P(double x,double y){return new Point(x,y);}
 DrawingContext d;
 void dot(double x,double y,double r,Brush b){d.DrawEllipse(b,null,P(x,y),r,r);}
 void halo(double x,double y,double r,string c){dot(x,y,r,new RadialGradientBrush(C("bf"+c),C("00"+c)));}
 void path(string s,Brush b){d.DrawGeometry(b,null,Geometry.Parse(s));}
 void gift(int x,int y,int w,int h,string a,string b,string ribbon){
 d.PushTransform(new TranslateTransform(x,y));var r=B(ribbon);var p=new Pen(r,2.6);
 for(int i=-1;i<=1;i+=2)d.DrawEllipse(null,p,P(w/2.0+i*5,-4),5,3.5);
 d.DrawRoundedRectangle(G(a,b),null,new Rect(1,3,w-2,h),2,2);d.DrawRoundedRectangle(B(a),null,new Rect(0,0,w,7),2,2);d.DrawRectangle(r,null,new Rect(w/2-3,0,6,h+3));d.Pop();}
 protected override void OnRender(DrawingContext dc){d=dc;var rand=new Random(9);
 if(snow)for(int i=0;i<44;i++){double x=13+rand.Next(214)+6*Math.Sin(time+i),y=(rand.Next(364)+time*rand.Next(9,24))%364;double r=rand.Next(6,17)*.1;halo(x,y,r*2,"b1daee");dot(x,y,r,B("deffffff"));}
 heading();d.PushTransform(new TranslateTransform(0,54));
 d.DrawEllipse(G("ffffff","bdd9ed"),null,P(120,289),91,13);d.DrawRectangle(G("995838","542b25"),null,new Rect(108,239,24,50));
 for(int i=3;i>=0;i--){double w=47+i*17,y=114+i*46;
 d.PushTransform(new TranslateTransform(120,y));d.PushTransform(new ScaleTransform(w/100,(81+i*12)/100.0));
 string edge="M-100,0 Q-86,12 -66,6 Q-51,21 -32,12 Q-8,31 13,16 Q38,24 53,10 Q71,17 81,7 Q94,10 100,0 ";
 path(edge+"Q42,-36 0,-100 Q-42,-36 -100,0Z",G(i==0?"50c396":"269a79","03352f"));
 path(edge+"Q93,-8 84,-8 Q70,3 52,-3 Q33,11 14,3 Q-6,17 -30,-1 Q-52,7 -66,-7 Q-82,-4 -91,-9Z",G("ffffff","c2ebf4"));
 d.Pop();d.Pop();
 double span=w*(.54+i*.045),baseY=y-18;
 d.DrawBezierCompat(P(120-span,baseY-12),P(120,baseY+17),P(120+span,baseY-12),new Pen(B("c49a51"),1.2));
 for(int j=0;j<7+i*2;j++){double u=2.0*j/(6+i*2)-1,x=120+span*u,yy=baseY+2.5-14.5*u*u;string c=new[]{"ffac32","ff4158","67edff","ffe57c"}[(j+i)%4];double f=glow?.79+.21*Math.Sin(time*3+j*2+i):.85;dot(x,yy,3.3,B("53443a"));d.PushOpacity(level);halo(x,yy,19*f,c);dot(x,yy,3.6*f,B(c));dot(x,yy,2*f,B("fff9d6"));d.Pop();}
 }
 int[] balls={115,74,94,128,139,119,80,173,123,164,162,177,66,219,102,212,145,221,181,229,117,258};
 for(int k=0;k<balls.Length;k+=2){int x=balls[k],y=balls[k+1];d.DrawRectangle(B("ffd586"),null,new Rect(x-2,y-10,4,5));dot(x,y+1,8,B("550c2434"));dot(x,y,7.5,k%6==2?G("fff396","e77d0c"):k%6==4?G("bfedff","3369c6"):G("ff7977","b20432"));dot(x-2,y-3,2,B("daffffff"));}
 d.PushOpacity(level);halo(120,34,34+(glow?4*Math.Sin(time*3):0),"ffbd32");d.Pop();path("M120,10 L127,25 144,27 132,39 135,56 120,48 105,56 108,39 96,27 113,25Z",level>.4?G("fffbd1","ff9e00"):G("cda86a","916331"));path("M120,10 L120,34 96,27 113,25Z M120,34 L144,27 132,39 135,56Z",B("88fffde0"));d.PushOpacity(level);shine(117,29,glow?7+4*Math.Sin(time*3):7);d.Pop();
 gift(51,264,37,25,"ff5354","ac1535","ffe58a");gift(85,278,27,17,"ffd260","e68927","c92b43");gift(147,260,32,31,"e72d51","921643","ffdf75");gift(128,278,29,17,"72cdeb","3566b8","fff7dd");if(burst<.85 && on){d.PushOpacity(1-burst/.85);for(int k=0;k<15;k++){double a=k*2.4,r=24+burst*72;shine(120+r*Math.Cos(a),81+r*.72*Math.Sin(a)+burst*23,3+k%5);}d.Pop();}d.Pop();d=null;}
 static MenuItem Item(ContextMenu m,string s,Action a){var i=new MenuItem{Header=s};i.Click+=(o,e)=>a();m.Items.Add(i);return i;}
 [STAThread]static void Main(string[] args){var tree=new Pine{Width=240,Height=364};if(args.Length>0&&args[0]=="preview"){if(args.Length>1){tree.toggle();for(int n=0;n<12;n++)tree.tick();}tree.Measure(new Size(240,364));tree.Arrange(new Rect(0,0,240,364));var bm=new RenderTargetBitmap(480,728,192,192,PixelFormats.Pbgra32);bm.Render(tree);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bm));using(var file=File.Create(tree.on?"Merry.png":"Off.png"))enc.Save(file);return;}
 var app=new Application();var area=SystemParameters.WorkArea;var win=new Window{Title="星夜 · 圣诞快乐",WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=null,ShowInTaskbar=false,Topmost=true,ResizeMode=ResizeMode.NoResize,Content=new Viewbox{Child=tree}};
 Action<double> size=z=>{double right=Double.IsNaN(win.Left)?area.Right-16:win.Left+win.Width,bottom=Double.IsNaN(win.Top)?area.Bottom-8:win.Top+win.Height;win.Width=240*z;win.Height=364*z;win.Left=right-win.Width;win.Top=bottom-win.Height;};size(.92);
 var menu=new ContextMenu();win.ContextMenu=menu;Item(menu,"小号",()=>size(.6));Item(menu,"中号",()=>size(.92));Item(menu,"大号",()=>size(1.15));menu.Items.Add(new Separator());
 foreach(var it in new[]{Item(menu,"始终置顶",()=>win.Topmost=!win.Topmost),Item(menu,"飘雪",()=>tree.snow=!tree.snow),Item(menu,"彩灯闪烁",()=>tree.glow=!tree.glow)}){it.IsCheckable=true;it.IsChecked=true;}menu.Items.Add(new Separator());Item(menu,"退出圣诞树",()=>win.Close());Point start=new Point();bool pressed=false;win.MouseLeftButtonDown+=(o,e)=>{start=e.GetPosition(win);pressed=win.CaptureMouse();};win.LostMouseCapture+=(o,e)=>pressed=false;
 win.MouseMove+=(o,e)=>{if(pressed && e.LeftButton==System.Windows.Input.MouseButtonState.Pressed && (e.GetPosition(win)-start).Length>4){pressed=false;win.ReleaseMouseCapture();win.DragMove();}};
 win.MouseLeftButtonUp+=(o,e)=>{if(pressed){pressed=false;win.ReleaseMouseCapture();tree.toggle();}};
 var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(40)};timer.Tick+=(o,e)=>{tree.tick();};timer.Start();app.Run(win);}
}
static class Curve{public static void DrawBezierCompat(this DrawingContext d,Point a,Point b,Point c,Pen p){var g=new StreamGeometry();using(var s=g.Open()){s.BeginFigure(a,false,false);s.QuadraticBezierTo(b,c,true,false);}d.DrawGeometry(null,p,g);}}

