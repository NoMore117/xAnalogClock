
/* Using
 Bitmap bmp = xAnalogClock(DateTime.Now.ToShortDateString(), label4.Size, DateTime.Now,
    new Font("Arial", 16, FontStyle.Regular), 2,
label4.BackColor, Color.DarkCyan, Color.Cyan, Color.Magenta, Color.Red);
 label4.Text = "";
*/
/public static Bitmap xAnalogClock(
    
     string pText,
     Size xsize,
     DateTime xtime,
     Font xfont,
     int xBorderSize,
     Color xBackgrp,
     Color xNumber,
     Color xHr,
     Color xMin,
     Color xSec)
   {
       double PI = Math.PI;
       Bitmap xbitmap = new Bitmap(xsize.Width, xsize.Height);
       Graphics g = Graphics.FromImage(xbitmap);
        g.FillRectangle(new SolidBrush(Color.Transparent), 0,0,xsize.Width,xsize.Height);
       Pen pen = new Pen(xNumber, xBorderSize);
       Point xy0 = new Point(xsize.Width / 2, xsize.Height / 2);
       int _r = xsize.Width / 2;
       // Draw board
       if (xBorderSize > 0)
       {
           Point p1 = new Point(xy0.X + (int)(_r * Math.Cos(0)),
              xy0.Y + (int)(_r * (Math.Sin(0))));

           for (int ii = 0; ii < 360; ii++)
           {
               Point p2 = new Point(xy0.X + (int)(_r * Math.Cos(PI * ii * 6 / 180)),
              xy0.Y + (int)(_r * (Math.Sin(-PI * ii * 6 / 180))));

               g.DrawLine(pen, p1, p2);
               p1 = p2;

           }
       }
       if (pText != "")
       {
           StringFormat _stf = new StringFormat();
           _stf.Alignment = StringAlignment.Center;
           g.DrawString(pText, xfont, new SolidBrush(xNumber), xsize.Width / 2, xsize.Height/2 + 10 , _stf);
       }
       _r -= 20;
       // ve so gio
       for (int i = 0; i < 60; i++)
       {
           Point pp = new Point(xy0.X + (int)(_r * Math.Cos(PI * i * 6 / 180) - 15),
                           xy0.Y + (int)(_r * (Math.Sin(-PI * i * 6 / 180))) - 10);
           if (i % 5 == 0)  // Ve So
           {
               int j = i / 5;
               int ss = 12 - j + 3; if (ss > 12) ss = ss - 12;
               if (ss == 12 | ss == 3 | ss == 6 | ss == 9)
               {
                   Font ff = new Font(xfont.FontFamily, xfont.Size + 3, FontStyle.Bold);
                   g.DrawString(ss.ToString(), ff, new SolidBrush(Color.DarkMagenta), pp);
               }
               else
               {
                   g.DrawString(ss.ToString(), xfont, new SolidBrush(xNumber), pp);
               }
           }
           // Ve Dau Cham
           int _rcham = _r - 20;
           Point paa = new Point(
               xy0.X + (int)(_rcham * Math.Cos(PI * (i - 180) * 6 / 180)),
               xy0.Y - (int)(_rcham * (Math.Sin(-PI * (i + 180) * 6 / 180))));

           g.FillEllipse(new SolidBrush(Color.YellowGreen), paa.X - 2, paa.Y - 2, 5, 5);

       }

       _r = _r - 20;

       // Ve gio
       int _hr = xtime.Hour;
       if (_hr > 12)
       {
           _hr -= 12;
       }
       _hr = _hr * 5 - 13;

       pen.Width = 8;
       pen.Color = Color.Orange;
       Point phr = new Point(
           xy0.X + (int)(_r * Math.Cos(PI * (_hr - 180) * 6 / 180)),
            xy0.Y - (int)(_r * (Math.Sin(-PI * (_hr + 180) * 6 / 180))));
       pen.Width = 8;
       pen.Color = Color.Red;
       g.DrawLine(pen, xy0, phr);

       _r += 10;
       //// Ve phut
       int _min = xtime.Minute - 15;
       Point pmin = new Point(
          xy0.X + (int)(_r * Math.Cos(PI * (_min - 180) * 6 / 180)),
           xy0.Y - (int)(_r * (Math.Sin(-PI * (_min + 180) * 6 / 180))));
       pen.Width = 5;
       pen.Color = Color.Olive;
       g.DrawLine(pen, xy0, pmin);


       //Ve giay
       int _sec = xtime.Second - 15;
       Point psec = new Point(
           xy0.X + (int)(_r * Math.Cos(PI * (_sec - 180) * 6 / 180)),
            xy0.Y - (int)(_r * (Math.Sin(-PI * (_sec + 180) * 6 / 180))));
       pen.Width = 2;
       pen.Color = Color.Blue;
       g.DrawLine(pen, xy0, psec);

       // Ve Tam dong ho
       g.FillEllipse(new SolidBrush(Color.YellowGreen), xy0.X - 10, xy0.Y - 10, 20, 20);
       g.FillEllipse(new SolidBrush(Color.Red), xy0.X - 3, xy0.Y - 3, 6, 6);

      

       return xbitmap;
   }
