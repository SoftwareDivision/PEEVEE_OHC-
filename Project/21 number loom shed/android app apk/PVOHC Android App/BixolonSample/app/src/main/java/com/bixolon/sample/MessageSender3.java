package com.bixolon.sample;
import android.os.AsyncTask;

import java.io.*;
import java.net.*;
import java.sql.SQLOutput;

public class MessageSender3 extends AsyncTask<String,Void,Void> {
    Socket s;
    DataOutputStream dos;
    PrintWriter pw;

    @Override
    protected Void doInBackground(String... voids) {
        String cmd=voids[0];
        try
        {
            s=new Socket("192.168.40.20",5800);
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
