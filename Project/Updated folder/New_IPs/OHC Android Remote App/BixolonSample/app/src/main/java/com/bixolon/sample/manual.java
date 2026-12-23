package com.bixolon.sample;

import android.annotation.SuppressLint;
import android.app.AlertDialog;
import android.app.ProgressDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.database.Cursor;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;
import android.os.AsyncTask;
import android.os.Bundle;
import android.support.v7.app.AppCompatActivity;
import android.view.MotionEvent;
import android.view.View;
import android.widget.Button;
import android.widget.CompoundButton;
import android.widget.TextView;
import android.widget.Toast;

import java.io.DataOutputStream;
import java.io.PrintWriter;
import java.net.Socket;
import java.sql.Connection;
import java.sql.Statement;
import java.sql.*;

public class manual extends AppCompatActivity {

    Button btnEmg;
    public static ProgressDialog PDialog = null;
    boolean isSuccess=false;

    ConnectionClass connectionClass;
    DbManager db;
    String ST_POS="";
    Button btn;
    Button btn1;
    Button btn2;
    Button btn3;
    Button btn5;
    Button btn6;
    String ip="";
    TextView txt;
    TextView txt1;
    TextView txt2;
    TextView txt3;
    String crane;
    String flag="";
    String fg="";
    String ulpoint;
    Connection con123;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_manual);
        btnEmg=(Button)findViewById(R.id.btnEmg);
        btnEmg.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                try
                {
                    Emergency emergency=new Emergency();
                    emergency.execute("");
                }
                catch (Exception er){}
            }
        });
        connectionClass = new ConnectionClass();

        crane = getIntent().getStringExtra("key");
        ulpoint=getIntent().getStringExtra("station");


        btn = (Button) findViewById(R.id.button4);        //Up button
        btn1 = (Button) findViewById(R.id.button5);      // Right Button
        btn2 = (Button) findViewById(R.id.button6);     // Down button
        btn3 = (Button) findViewById(R.id.button7);     //Left button
        btn5 = (Button) findViewById(R.id.button8);     // Go button
        //btn6 = (Button) findViewById(R.id.switch1);
        Button btn4 = (Button) findViewById(R.id.button9);     //Stop button

        txt = (TextView) findViewById(R.id.textView3);
        txt1 = (TextView) findViewById(R.id.textView12);
        txt2 = (TextView) findViewById(R.id.textView11);
        txt3 = (TextView) findViewById(R.id.textView13);
        ST_POS="";


        try
        {
            //Checking the WiFi connection
            db=new DbManager(getApplicationContext());

            WifiManager wifiMan = (WifiManager) getApplicationContext().getSystemService(Context.WIFI_SERVICE);
            WifiInfo wifiInf = wifiMan.getConnectionInfo();
            int ipAddress = wifiInf.getIpAddress();
            ip = String.format("%d.%d.%d.%d", (ipAddress & 0xff),(ipAddress >> 8 & 0xff),(ipAddress >> 16 & 0xff),(ipAddress >> 24 & 0xff));
        }
        catch (Exception ert){ip="192.168.40.51";}

        //UP button
        btn.setOnTouchListener(new View.OnTouchListener() {


            @SuppressLint("ClickableViewAccessibility")
            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {
                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt.setText("UP");
                    txt2.setText("");
                    txt3.setText("");
                    txt1.setText("");

                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {
                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("U:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("U:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("U:"+ip);
                        }
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt.setText("");
                    txt2.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {

                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("B:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("B:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("B:"+ip);
                        }
                    }
                }
                return true;
            }

        });

        //Right button
        btn1.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {


                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt2.setText("RIGHT");
                    txt.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");

                    if(flag.equals("1"))
                    {

                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("R:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("R:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("R:"+ip);
                        }
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    txt1.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {
                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("B:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("B:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("B:"+ip);
                        }
                    }
                }
                return true;
            }

        });

        //Down Button
        btn2.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {


                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt3.setText("DOWN");
                    txt1.setText("");
                    txt.setText("");
                    txt2.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");

                    if(flag.equals("1"))
                    {

                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("D:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("D:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("D:"+ip);
                        }
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt3.setText("");
                    txt1.setText("");
                    txt.setText("");
                    txt2.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {

                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("B:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("B:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("B:"+ip);
                        }
                    }
                }
                return true;
            }

        });

        //Left button
        btn3.setOnTouchListener(new View.OnTouchListener() {


            @Override
            public boolean onTouch(View view, MotionEvent motionEvent) {
                if (motionEvent.getAction() == MotionEvent.ACTION_DOWN) {
                    txt1.setText("LEFT");
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {
                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("L:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("L:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("L:"+ip);
                        }
                    }
                } else if (motionEvent.getAction() == MotionEvent.ACTION_UP) {
                    txt1.setText("");
                    txt2.setText("");
                    txt.setText("");
                    txt3.setText("");
                    CheckCon checkCon=new CheckCon();
                    checkCon.execute("");
                    if(flag.equals("1"))
                    {
                        if(crane.equals("A"))
                        {
                            MessageSender11 messageSender11=new MessageSender11();
                            messageSender11.execute("B:"+ip);
                        }
                        else if(crane.equals("B"))
                        {
                            MessageSender1 messageSender=new MessageSender1();
                            messageSender.execute("B:"+ip);
                        }
                        else if(crane.equals("C"))
                        {
                            MessageSender13 messageSender13=new MessageSender13();
                            messageSender13.execute("B:"+ip);
                        }
                    }
                }
                return true;
            }

        });

        //Go button
        btn5.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                try
                {
                    AlertDialog.Builder builder = new AlertDialog.Builder( manual.this);
                    builder.setTitle(R.string.app_name);
                    builder.setMessage("Do you want to send GO command ?");
                    builder.setPositiveButton("Yes", new DialogInterface.OnClickListener() {
                        public void onClick(DialogInterface dialog, int id) {
                            dialog.dismiss();

                            StopGo stopGo=new StopGo();
                            stopGo.execute("G");

                            if(fg.equals("1"))
                            {

                                //Selection of Crane
                                if(crane.equals("A"))
                                {
                                    try
                                    {
                                       if(ulpoint.contains("1"))
                                       {
                                           ST_POS="54642";
                                           OHA oha=new OHA();
                                           oha.execute(ST_POS+":"+ip);
                                       }
                                       else if(ulpoint.contains("2"))
                                       {
                                           ST_POS="162125";
                                           OHA oha=new OHA();
                                           oha.execute(ST_POS+":"+ip);
                                       }

//                                       Cursor cr=db.get_LOOM_POS(ulpoint,crane);;
//                                        if(cr!=null)
//                                        {
//                                            cr.moveToPosition(0);
//                                            ST_POS=cr.getString(0);
//                                            OHA oha=new OHA();
//                                            oha.execute(ST_POS+":"+ip);
//                                        }
                                    }
                                    catch (Exception er){Toast.makeText(getApplicationContext(),er.toString(),Toast.LENGTH_LONG).show();return;}
                                }
                                else if(crane.equals("B"))
                                {

                                    try
                                    {
                                        if(ulpoint.contains("1"))
                                        {
                                            ST_POS="53731";
                                            OHB ohb=new OHB();
                                            ohb.execute(ST_POS+":"+ip);
                                        }
                                        else if(ulpoint.contains("2"))
                                        {
                                            ST_POS="161761";
                                            OHB ohb=new OHB();
                                            ohb.execute(ST_POS+":"+ip);
                                        }

//                                        Cursor cr=db.get_LOOM_POS(ulpoint,crane);
//                                        if(cr!=null)
//                                        {
//                                            cr.moveToPosition(0);
//                                            ST_POS=cr.getString(0);
//                                            OHB ohb=new OHB();
//                                            ohb.execute(ST_POS+":"+ip);
//                                        }
                                    }
                                    catch (Exception er){Toast.makeText(getApplicationContext(),er.toString(),Toast.LENGTH_LONG).show();return;}
                                }
                                else if(crane.equals("C"))
                                {
                                    try
                                    {
                                        if(ulpoint.contains("1"))
                                        {
                                            ST_POS="53372";
                                            OHC ohc=new OHC();
                                            ohc.execute(ST_POS+":"+ip);
                                        }
                                        else if(ulpoint.contains("2"))
                                        {
                                            ST_POS="161247";
                                            OHC ohc=new OHC();
                                            ohc.execute(ST_POS+":"+ip);
                                        }

//                                        Cursor cr=db.get_LOOM_POS(ulpoint,crane);
//                                        if(cr!=null)
//                                        {
//                                            cr.moveToPosition(0);
//                                            ST_POS=cr.getString(0);
//                                            OHC ohc=new OHC();
//                                            ohc.execute(ST_POS+":"+ip);
//                                        }
                                    }
                                    catch (Exception er){Toast.makeText(getApplicationContext(),er.toString(),Toast.LENGTH_LONG).show();return;}
                                }
                            }
                        }
                    });
                    builder.setNegativeButton("No", new DialogInterface.OnClickListener() {
                        public void onClick(DialogInterface dialog, int id) {
                            dialog.dismiss();
                        }
                    });
                    AlertDialog alert = builder.create();
                    alert.show();

                }
                catch (Exception er){Toast.makeText(getApplicationContext(),er.toString(),Toast.LENGTH_LONG).show();return;}
            }
        });
    }

    public void stop(View view) {
        try
        {
            AlertDialog.Builder builder = new AlertDialog.Builder( manual.this);
            builder.setTitle(R.string.app_name);
            builder.setMessage("Do you want to send STOP command ?");

            builder.setPositiveButton("Yes", new DialogInterface.OnClickListener() {
                public void onClick(DialogInterface dialog, int id) {
                    dialog.dismiss();
                    StopGo stopGo=new StopGo();
                    stopGo.execute("S");

                    if(crane.equals("A"))
                    {
                        MessageSender11 messageSender11=new MessageSender11();
                        messageSender11.execute("S:"+ip);
                    }
                    else if(crane.equals("B"))
                    {
                        MessageSender1 messageSender=new MessageSender1();
                        messageSender.execute("S:"+ip);
                    }
                    else if(crane.equals("C"))
                    {
                        MessageSender13 messageSender13=new MessageSender13();
                        messageSender13.execute("S:"+ip);
                    }

                    Intent intent = new Intent(manual.this, afterRollDoffing.class);
                    startActivity(intent);
                    finish();

                    /*
                    if(fg.equals("1"))
                    {
                        CheckCon checkCon=new CheckCon();
                        checkCon.execute("");
                        if(flag.equals("1"))
                        {
                        }
                        else
                        {
                            Toast.makeText(getApplicationContext(),"Wait till the crane reach to trolley",Toast.LENGTH_LONG).show();
                            return;
                        }
                    } */
                }
            });
            builder.setNegativeButton("No", new DialogInterface.OnClickListener() {
                public void onClick(DialogInterface dialog, int id) {
                    dialog.dismiss();
                }
            });
            AlertDialog alert = builder.create();
            alert.show();

        }
        catch (Exception er){}
    }

    public class StopGo extends AsyncTask<String, String,String> {
        @Override
        protected String doInBackground(String... voids) {
            String res=voids[0];
            if(res.equals("G"))
            {
                try {
                    Connection con=connectionClass.CONN("PeeveeOHCPosSystem1");
                    if(con!=null)
                    {
                        String query4 = "Update OH_ManualOper_Status set manualSt='0' where OHC='" + crane + "'";
                        Statement stmt = con.createStatement();
                        stmt.executeUpdate(query4);

                        //String query = "update Manual_OHOperation set Oper='BR',status='0' where OHCrane='"+crane+"'";
                        String query = "update OHStatus_Data set statuscode='I' where OHCrane='"+crane+"'";
                        Statement st = con.createStatement();
                        st.executeUpdate(query);

                        con.close();
                        fg="1";
                    }
                    else
                    {
                        fg="";
                    }
                } catch (Exception ee) {
                    fg="";
                }
            }
            else if(res.equals("S"))
            {
                try {
                    Connection con=connectionClass.CONN("PeeveeOHCPosSystem1");
                    if(con!=null)
                    {
                        String query4 = "Update OH_ManualOper_Status set manualSt='0' where OHC='" + crane + "'";
                        Statement stmt = con.createStatement();
                        stmt.executeUpdate(query4);

                        String query = "update Manual_OHOperation set Oper='BR',status='0' where OHCrane='"+crane+"'";
                        Statement st = con.createStatement();
                        st.executeUpdate(query);
                        con.close();
                        fg="1";
                    }
                    else
                    {
                        fg="";
                    }
                } catch (Exception ee) {
                    fg="";
                }
            }
            return null;
        }
    }

    public class Emergency extends AsyncTask<String, String,String> {
        @Override
        protected String doInBackground(String... voids) {
            try {
                if(crane.equals("A"))
                {
                    try {
                        Socket s = new Socket("192.168.40.20", 6001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                }
                else if(crane.equals("B"))
                {
                    try {
                        Socket s = new Socket("192.168.40.20", 7001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                }
                else if(crane.equals("C"))
                {
                    try {
                        Socket s = new Socket("192.168.40.20", 5001);
                        PrintWriter pw = new PrintWriter(s.getOutputStream());
                        pw.write("E");
                        pw.flush();
                        pw.close();
                        s.close();
                    } catch (Exception ee) {
                        System.out.println(ee.toString());
                    }
                }
            } catch (Exception ee) {
            }
            return null;
        }
    }

    public class CheckCon extends AsyncTask<String, String,String> {
        @Override
        protected String doInBackground(String... voids) {
            try {
                Connection con=connectionClass.CONN("PeeveeOHCPosSystem1");
                if(con!=null)
                {
                    try {
                        String q4 = "Select manualSt from OH_ManualOper_Status where OHC='" + crane + "' ";
                        Statement stmt = con.createStatement();
                        ResultSet rs=stmt.executeQuery(q4);
                        if(rs.next())
                        {
                            flag=rs.getString("manualSt");
                        }
                        rs.close();
                        con.close();
                    } catch (Exception ee) {
                        flag="";
                    }
                }
                else
                {
                    flag="";
                }
            } catch (Exception ee) {
                System.out.println(ee.toString());
                flag="";
            }
            return null;
        }
    }


        public class MessageSender1 extends AsyncTask<String, String,String> {
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd = "";

        @Override
        protected String doInBackground(String... voids) {
            try {
                cmd = voids[0];
                s = new Socket("192.168.40.20", 7700);
                pw = new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
            } catch (Exception ee) {
                System.out.println(ee.toString());
                isSuccess=false;
            }
            return null;
        }
    }


    public class MessageSender11 extends AsyncTask<String,String,String>{
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd="";

        @Override
        protected String doInBackground(String... voids) {
            try
            {
                cmd=voids[0];
                s=new Socket("192.168.40.20",6700);
                pw=new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                isSuccess=true;
            }
            catch (Exception ee){
                System.out.println(ee.toString());
                isSuccess=false;
            }
            return null;
        }
    }

    public class MessageSender13  extends AsyncTask<String,String,String>{
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd="";

        @Override
        protected String doInBackground(String... voids) {
            try
            {
                cmd=voids[0];
                s=new Socket("192.168.40.20",5700);
                pw=new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                isSuccess=true;
            }
            catch (Exception ee){
                System.out.println(ee.toString());
                isSuccess=false;
            }
            return null;
        }

    }


    public class OHA extends AsyncTask<String,String,String>{
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd="";
        boolean st=false;

        @Override
        protected String doInBackground(String... voids) {
            try
            {
                cmd=voids[0];
                s=new Socket("192.168.40.20",6000);
                pw=new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                st=true;
            }
            catch (Exception ee){
                System.out.println(ee.toString());
                st=false;
            }
            return null;
        }

    }

    public class OHB extends AsyncTask<String,String,String>{
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd="";
        boolean st=false;

        @Override
        protected String doInBackground(String... voids) {
            try
            {
                cmd=voids[0];
                s=new Socket("192.168.40.20",7000);
                pw=new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                st=true;
            }
            catch (Exception ee){
                System.out.println(ee.toString());
                st=false;
            }
            return null;
        }

    }

    public class OHC extends AsyncTask<String,String,String>{
        Socket s;
        DataOutputStream dos;
        PrintWriter pw;
        String cmd="";
        boolean st=false;

        @Override
        protected String doInBackground(String... voids) {
            try
            {
                cmd=voids[0];
                s=new Socket("192.168.40.20",5000);
                pw=new PrintWriter(s.getOutputStream());
                pw.write(cmd);
                pw.flush();
                pw.close();
                s.close();
                st=true;
            }
            catch (Exception ee){
                System.out.println(ee.toString());
                st=false;
            }
            return null;
        }

    }
}
