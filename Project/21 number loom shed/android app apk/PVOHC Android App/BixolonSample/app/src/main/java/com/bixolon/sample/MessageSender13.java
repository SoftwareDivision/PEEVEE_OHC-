package com.bixolon.sample;
import java.io.*;
import java.net.*;
import java.sql.SQLOutput;
import android.os.AsyncTask;

public class MessageSender13  extends AsyncTask<String,Void,Void>{
    Socket s;
    DataOutputStream dos;
    PrintWriter pw;

    @Override
    protected Void doInBackground(String... voids) {
        String cmd=voids[0];
        try
        {
            s=new Socket("192.168.40.20",5700);
            pw=new PrintWriter(s.getOutputStream());
            pw.write(cmd);
            pw.flush();
            pw.close();
            s.close();
        }
        catch (Exception ee){

            System.out.println(ee.toString());
        }
        return null;
    }

}
