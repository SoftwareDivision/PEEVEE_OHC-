package com.bixolon.sample;

import android.app.ProgressDialog;
import android.content.Context;
import android.content.DialogInterface;
import android.content.Intent;
import android.database.Cursor;
import android.net.wifi.WifiInfo;
import android.net.wifi.WifiManager;
import android.os.AsyncTask;
import android.os.Build;
import android.os.Bundle;
import android.os.StrictMode;
import android.support.v7.app.AppCompatActivity;
import android.text.Editable;
import android.text.InputFilter;
import android.text.TextWatcher;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.ProgressBar;
import android.widget.Spinner;
import android.widget.TextView;
import android.widget.Toast;

import java.io.PrintWriter;
import java.net.Socket;
import java.sql.Array;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Calendar;

public class afterRollDoffing extends AppCompatActivity {
    ConnectionClass connectionClass;
    Button btn;
    ProgressBar pbbar;
    Connection con;
    EditText slp;
    String scanloomp,crane,lps,no;
    String deviceid="DEV1"; //   DEV1-192.168.40.51, DEV2-192.168.40.52
    String operator="OP1";
    int port=502;
    String track="1";
    int no1;
    String ip="192.168.40.91";
    Spinner LUL;
    Spinner STN;
    String ToOper,FromOper;
    String S;
    String Sno;
    String time;
    String currentDate;
    TextView pbMSG;
    DbManager db;
    String Loom_Pos="";
    String devip="";

    String[] AS1 = {"AL521","AL522","AL523","AL524","AL525","AL526","AL527","AL528","AL529","AL531","AL533","AL535","AL537","AL539","AL541","AL543","AL569","AL570","AL571","AL572","AL573","AL574","AL575","AL576","AL577","AL578","AL579","AL580","AL581","AL582","AL583","AL584"};

    String[] BS1 = {"BL545","BL547","BL549","BL551","BL553","BL555","BL557","BL559","BL544","BL542","BL540","BL538","BL536","BL534","BL532","BL530","BL585","BL586","BL587","BL588","BL589","BL590","BL591","BL592","BL593","BL594","BL595","BL596","BL597","BL598","BL599","BL600"};

    String[] CS1 = {"CL568","CL567","CL566","CL565","CL564","CL563","CL562","CL561","CL546","CL548","CL550","CL552","CL554","CL556","CL558","CL560","CL601","CL602","CL603","CL604","CL605","CL606","CL607","CL608","CL609","CL610","CL611","CL612","CL613","CL614","CL615","CL616"};
    int flag=0;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_after_roll_doffing);
        LUL= (Spinner) findViewById(R.id.spinner2);
        pbbar = (ProgressBar) findViewById(R.id.pbbar);
        pbbar.setVisibility(View.GONE);

        ArrayAdapter<String> myAdapter = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, getResources().getStringArray(R.array.operation)  );
        myAdapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        LUL.setAdapter(myAdapter);

        /*STN = (Spinner) findViewById(R.id.spinner3);
        ArrayAdapter<String> myAdapter1 = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, getResources().getStringArray(R.array.number)  );
        myAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
        STN.setAdapter(myAdapter1);*/

        connectionClass = new ConnectionClass();
        db=new DbManager(this);
        btn=(Button) findViewById(R.id.button3);
        slp = (EditText) findViewById(R.id.scanlp);
        slp.setFilters(new InputFilter[] {new InputFilter.AllCaps()});
        pbMSG=(TextView) findViewById(R.id.textView15);
        pbMSG.setVisibility(View.GONE);

        try
        {
            WifiManager wifiMan = (WifiManager) getApplicationContext().getSystemService(Context.WIFI_SERVICE);
            WifiInfo wifiInf = wifiMan.getConnectionInfo();
            int ipAddress = wifiInf.getIpAddress();
            devip = String.format("%d.%d.%d.%d", (ipAddress & 0xff),(ipAddress >> 8 & 0xff),(ipAddress >> 16 & 0xff),(ipAddress >> 24 & 0xff));
        }
        catch (Exception ert){devip="192.168.40.51";}

        //To show crane(A,B,C) wise stations(1 or 2)
        slp.addTextChangedListener(new TextWatcher() {


            @Override
            public void beforeTextChanged(CharSequence charSequence, int i, int i1, int i2) {

            }

            @Override
            public void onTextChanged(CharSequence charSequence, int i, int i1, int i2) {

            }

            @Override
            public void afterTextChanged(Editable editable) {
            try
            {

                if(slp.getText().toString().length()==5)
                {
                    //declaring variable to get the value from text field
                    String s=slp.getText().toString();

                    if ( s.startsWith("AL")) {
                        ArrayList<String> arrayList = new ArrayList<>();
                        arrayList.add("Select");
                        arrayList.add("AS1 Shed 21");
                        arrayList.add("AS2 Shed 22");
                        STN = (Spinner) findViewById(R.id.spinner3);
                        ArrayAdapter<String> myAdapter1 = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, arrayList  );
                        myAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        STN.setAdapter(myAdapter1);
                    }
                    else if (s.startsWith("BL")){
                        ArrayList<String> arrayList = new ArrayList<>();
                        arrayList.add("Select");
                        arrayList.add("BS1 Shed 21");
                        arrayList.add("BS2 Shed 22");
                        STN = (Spinner) findViewById(R.id.spinner3);
                        ArrayAdapter<String> myAdapter1 = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, arrayList  );
                        myAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        STN.setAdapter(myAdapter1);
                    }
                    else if (s.startsWith("CL")){
                        ArrayList<String> arrayList = new ArrayList<>();
                        arrayList.add("Select");
                        arrayList.add("CS1 Shed 21");
                        arrayList.add("CS2 Shed 22");
                        STN = (Spinner) findViewById(R.id.spinner3);
                        ArrayAdapter<String> myAdapter1 = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, arrayList  );
                        myAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                        STN.setAdapter(myAdapter1);
                    }
                }
            }
            catch (Exception ee) {
                Toast.makeText(getApplicationContext(),ee.toString(),Toast.LENGTH_LONG).show();return;
            }

            }

        });

        //Event function to Call the crane
        btn.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(final View view) {
                try {
                    if (pbbar.getVisibility()== View.GONE && pbMSG.getVisibility()==View.GONE)
                    {
                        scanloomp =slp.getText().toString();

                        if(scanloomp.trim().equals(""))
                        {
                            Toast.makeText(getApplicationContext(),"Please SCAN LOOM MACHINE OR PALLETTE BARCODE!",Toast.LENGTH_LONG).show();
                        }
                        else
                        {

                            if ( scanloomp.startsWith("AL")) {


                                for (int i = 0; i <= AS1.length - 1; i++) {
                                    if(scanloomp.equals(AS1[i]))
                                    {
                                        flag=1;
                                        break;
                                    }
                                    else
                                    {
                                        flag=0;
                                    }

                                }
                            }

                            if ( scanloomp.startsWith("BL")) {
                                for (int i = 0; i <= BS1.length - 1; i++) {
                                    if(scanloomp.equals(BS1[i]))
                                    {
                                        flag=1;
                                        break;
                                    }
                                    else
                                    {
                                        flag=0;
                                    }

                                }
                            }

                            if ( scanloomp.startsWith("CL")) {
                                for (int i = 0; i <= CS1.length - 1; i++) {
                                    if(scanloomp.equals(CS1[i]))
                                    {
                                        flag=1;
                                        break;
                                    }
                                    else
                                    {
                                        flag=0;
                                    }

                                }
                            }



                            if (flag==1)
                            {
                                try {


                                    crane = scanloomp.substring(0,1);
                                    int FLG=0;

                                    try{
                                        lps = scanloomp.substring(1,2);
                                        no = scanloomp.substring(2);
                                        no1 = Integer.parseInt(no);
                                        FLG=1;
                                    }
                                    catch (Exception er)
                                    {
                                        Toast.makeText(getApplicationContext(),er.getMessage().toString(),Toast.LENGTH_LONG).show();
                                        FLG=0;
                                    }


                                    if(FLG==1)
                                    {
                                        Calendar calendar1 = Calendar.getInstance();
                                        SimpleDateFormat format3 = new SimpleDateFormat("H:mm:ss");
                                        time = "" + format3.format(calendar1.getTime());
                                        System.out.println(time+")))))))))))))))))))))))))))))))");
                                        Calendar calendar = Calendar.getInstance();
                                        SimpleDateFormat currentDate1 = new SimpleDateFormat("dd/MM/yyyy");
                                        currentDate= currentDate1.format(calendar.getTime());

                                        if(lps.equals("L")){
                                            String LDULD=LUL.getSelectedItem().toString();
                                            if(LDULD.equals("LOAD"))
                                            {
                                                ToOper="UL";
                                                FromOper="L";
                                            }
                                            else
                                            {
                                                ToOper="L";
                                                FromOper="UL";
                                            }



                                            String ToSTN=STN.getSelectedItem().toString().trim();
                                            String CR=ToSTN.substring(0,1);
                                            S=ToSTN.substring(1,ToSTN.length()-9);
                                            Sno=ToSTN.substring(2,ToSTN.length()-7);

//                                            String ToSTN=STN.getSelectedItem().toString().trim();
//                                            String CR=ToSTN.substring(0,1);
//                                            S=ToSTN.substring(1,1);
//                                            Sno=S.substring(1);

                                            //Toast.makeText(getApplicationContext(),S+"-"+Sno,Toast.LENGTH_LONG).show();

                                            if(crane.equals(CR))
                                            {

                                                if(crane.equals("A"))
                                                {
                                                    track="1";
                                                    ip="192.168.40.93";
                                                }
                                                else if(crane.equals("B"))
                                                {
                                                    track="2";
                                                    ip="192.168.40.92";
                                                }
                                                else if(crane.equals("C"))
                                                {
                                                    track="3";
                                                    ip="192.168.40.91";
                                                }

                                                try
                                                {
//                                                    Loom_Pos="1200";
//                                                    SyncData syncData=new SyncData();
//                                                    syncData.execute(Loom_Pos,crane);

                                                    Cursor cr=db.get_LOOM_POS(no,crane);
                                                    if(cr!=null)
                                                    {
                                                        cr.moveToPosition(0);
                                                        Loom_Pos=cr.getString(0);
                                                        SyncData syncData=new SyncData();
                                                        syncData.execute(Loom_Pos,crane);
                                                    }
                                                }
                                                catch (Exception er){Toast.makeText(getApplicationContext(),er.toString(),Toast.LENGTH_LONG).show();}
                                            }
                                            else
                                            {
                                                Toast.makeText(getApplicationContext(),"Select valid Station to unload the Roll!",Toast.LENGTH_LONG).show();
                                                Thread.sleep(2000);
                                                Intent intent = new Intent(afterRollDoffing.this, Page1.class);
                                                startActivity(intent);
                                                finish();
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.out.println(ex.getMessage());
                                    Toast.makeText(getApplicationContext(),ex.toString(),Toast.LENGTH_LONG).show();
                                }
                            }
                            else
                            {
                                Toast.makeText(getApplicationContext(),"Scan valid loom as per crane!",Toast.LENGTH_LONG).show();
                            }
                        }
                    }
                    else
                    {
                        Toast.makeText(getApplicationContext(),"Wait for some time. Crane is busy!!!!",Toast.LENGTH_LONG).show();
                    }
                }
                catch (Exception et){Toast.makeText(getApplicationContext(),et.toString(),Toast.LENGTH_LONG).show();}
            }
        });

    }

    public class SyncData extends AsyncTask<String,String,String> {
        String z = "";
        String OH,POS;
        Boolean isSuccess = false;
        ProgressDialog progress;
        String STATUS="";

        @Override
        protected void onPreExecute() {
            progress = null;
            progress = ProgressDialog.show(afterRollDoffing.this,
                    getString(R.string.app_name),
                    getString(R.string.CMSG), true);
            OH="";
            POS="";
            STATUS="";
        }

        @Override
        protected void onPostExecute(String r) {
            if(isSuccess==true)
            {
                progress.dismiss();
                Intent intent = new Intent(afterRollDoffing.this, manual.class);
                intent.putExtra("key",crane);
                intent.putExtra("station",Sno);
                startActivity(intent);
                finish();
            }
            else
            {
                progress.dismiss();



                if(STATUS.equals("BUSY"))
                {
                    android.app.AlertDialog.Builder builder
                            = new android.app.AlertDialog
                            .Builder(afterRollDoffing.this);
                    builder.setMessage("Crane-"+OH+" is BUSY!!");
                    builder.setTitle("Alert!");
                    builder.setCancelable(false);
                    builder
                            .setPositiveButton(
                                    "OK",
                                    new DialogInterface
                                            .OnClickListener() {
                                        @Override
                                        public void onClick(DialogInterface dialog,
                                                            int which)
                                        {
                                        }
                                    });
                    android.app.AlertDialog alertDialog = builder.create();

                    // Show the Alert Dialog box
                    alertDialog.show();
                }
                else if(STATUS.equals("FAIL"))
                {
                    android.app.AlertDialog.Builder builder
                            = new android.app.AlertDialog
                            .Builder(afterRollDoffing.this);
                    builder.setMessage("FAILED to do operation!!");
                    builder.setTitle("Alert!");
                    builder.setCancelable(false);
                    builder
                            .setPositiveButton(
                                    "OK",
                                    new DialogInterface
                                            .OnClickListener() {
                                        @Override
                                        public void onClick(DialogInterface dialog,
                                                            int which)
                                        {
                                        }
                                    });
                    android.app.AlertDialog alertDialog = builder.create();

                    // Show the Alert Dialog box
                    alertDialog.show();
                }
                else if(STATUS.equals(""))
                {
                    android.app.AlertDialog.Builder builder
                            = new android.app.AlertDialog
                            .Builder(afterRollDoffing.this);
                    builder.setMessage("FAILED to get status of crane!!");
                    builder.setTitle("Alert!");
                    builder.setCancelable(false);
                    builder
                            .setPositiveButton(
                                    "OK",
                                    new DialogInterface
                                            .OnClickListener() {
                                        @Override
                                        public void onClick(DialogInterface dialog,
                                                            int which)
                                        {
                                        }
                                    });
                    android.app.AlertDialog alertDialog = builder.create();

                    // Show the Alert Dialog box
                    alertDialog.show();
                    slp.setText("");
                    ArrayList<String> arrayList = new ArrayList<>();
                    arrayList.add("");
                    STN = (Spinner) findViewById(R.id.spinner3);
                    ArrayAdapter<String> myAdapter1 = new ArrayAdapter<String>(afterRollDoffing.this, android.R.layout.simple_list_item_1, arrayList  );
                    myAdapter1.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
                    STN.setAdapter(myAdapter1);
                }
            }
            OH="";
            POS="";
            STATUS="";

        }

        @Override

        protected String doInBackground (String...params){
            POS=params[0];
            OH=params[1];
            if (POS.equals("") || OH.equals(""))
            {

            }
            else
            {
                StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
                StrictMode.setThreadPolicy(policy);

                con = connectionClass.CONN("PeeveeOHCPosSystem1");
                if (con == null) {
                    System.out.println("not connect");
                } else {
                    try
                    {
                        String q="select statuscode from OHStatus_Data where OHCrane='"+OH+"'";
                        Statement st=con.createStatement();
                        ResultSet rt=st.executeQuery(q);
                        if(rt.next())
                        {
                            STATUS=rt.getString(1);
                        }
                        rt.close();
                        st.close();

                        if(STATUS.equals("I"))
                        {
                            try
                            {
                                //check is there any entry in OHRequest_Queue_Data for called crane
                                //if present the delete all request from OHRequest_Queue_Data for that particular crane
                                String qre="select * from OHRequest_Queue_Data where OHCrane='"+OH+"'";
                                Statement stre=con.createStatement();
                                ResultSet rtre=stre.executeQuery(qre);
                                if(rtre.next())
                                {
                                    String del="delete from OHRequest_Queue_Data where OHCrane='"+OH+"'";
                                   Statement stdel=con.createStatement();
                                    stdel.executeUpdate(del);
                                }
                                rtre.close();


                                String qr="update OH_ManualOper_Status set manualSt='0' where OHC='"+OH+"'";
                                Statement stu=con.createStatement();
                                stu.executeUpdate(qr);

                                try
                                {
                                    String query4 = "Insert into OHRequest_Queue_Data(OHCrane,OHTrack,LPS_From,LPS_From_No,L_UL_From,LPS_To,LPS_To_No,L_UL_To,ipaddress,port,reqdt,reqtime,deviceID,Operator) values('"+OH+"','"+track+"','"+lps+"','"+no1+"','"+FromOper+"','"+S+"','"+Sno+"','"+ToOper+"','"+ ip +"',"+ port +",'"+ currentDate +"','"+ time +"','"+deviceid+"','"+operator+"')";
                                    Statement stmt = con.createStatement();
                                    stmt.executeUpdate(query4);

                                    String qrupd="update OHStatus_Data set statusCode='B' where OHCrane='"+OH+"'";
                                    Statement stupd=con.createStatement();
                                    stupd.executeUpdate(qrupd);

                                    //send pos to server appln
                                    if(OH.equals("A"))
                                    {
                                        Socket s=new Socket("192.168.40.20",6000);
                                        PrintWriter pw=new PrintWriter(s.getOutputStream());
                                        pw.write(POS+":"+devip);
                                        pw.flush();
                                        pw.close();
                                        s.close();
                                        POS="";
                                        try
                                        {
                                            String q1 = "select manualSt from OH_ManualOper_Status where OHC='A'";
                                            Statement st1=con.createStatement();
                                            while (true)
                                            {
                                                ResultSet rs=st1.executeQuery(q1);
                                                if(rs.next())
                                                {
                                                    String manual=rs.getString(1);
                                                    if(manual.equals("1"))
                                                    {
                                                        String qre1="select * from OHRequest_Queue_Data where OHCrane='A'";
                                                        Statement stre1=con.createStatement();
                                                        ResultSet rtre1=stre1.executeQuery(qre1);
                                                        if(rtre1.next())
                                                        {
                                                            STATUS="I";
                                                            isSuccess=true;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        else {
                                                            STATUS="";
                                                            isSuccess=false;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        //rtre1.close();
//                                                        STATUS="I";
//                                                        isSuccess=true;
//                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    STATUS="";
                                                    isSuccess=false;
                                                    break;
                                                }
                                            }
                                        }
                                        catch(Exception ee){
                                            System.out.println(ee.getMessage());
                                            STATUS="FAIL";
                                            isSuccess=false;
                                        }
                                    }
                                    else if(OH.equals("B"))
                                    {
                                        Socket s=new Socket("192.168.40.20",7000);
                                        PrintWriter pw=new PrintWriter(s.getOutputStream());
                                        pw.write(POS+":"+devip);
                                        pw.flush();
                                        pw.close();
                                        s.close();
                                        POS="";
                                        try
                                        {
                                            String q1 = "select manualSt from OH_ManualOper_Status where OHC='B'";
                                            Statement st1=con.createStatement();
                                            while (true)
                                            {
                                                ResultSet rs=st1.executeQuery(q1);
                                                if(rs.next())
                                                {
                                                    String manual=rs.getString(1);
                                                    if(manual.equals("1"))
                                                    {
                                                        String qre1="select * from OHRequest_Queue_Data where OHCrane='B'";
                                                        Statement stre1=con.createStatement();
                                                        ResultSet rtre1=stre1.executeQuery(qre1);
                                                        if(rtre1.next())
                                                        {
                                                            STATUS="I";
                                                            isSuccess=true;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        else {
                                                            STATUS="";
                                                            isSuccess=false;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        //rtre1.close();
//                                                        STATUS="I";
//                                                        isSuccess=true;
//                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    STATUS="";
                                                    isSuccess=false;
                                                    break;
                                                }
                                            }
                                        }
                                        catch(Exception ee){
                                            System.out.println(ee.getMessage());
                                            STATUS="FAIL";
                                            isSuccess=false;
                                        }
                                    }
                                    else if(OH.equals("C"))
                                    {
                                        Socket s=new Socket("192.168.40.20",5000);
                                        PrintWriter pw=new PrintWriter(s.getOutputStream());
                                        pw.write(POS+":"+devip);
                                        pw.flush();
                                        pw.close();
                                        s.close();
                                        POS="";
                                        try
                                        {
                                            String q1 = "select manualSt from OH_ManualOper_Status where OHC='C'";
                                            Statement st1=con.createStatement();
                                            while (true)
                                            {
                                                ResultSet rs=st1.executeQuery(q1);
                                                if(rs.next())
                                                {
                                                    String manual=rs.getString(1);
                                                    if(manual.equals("1"))
                                                    {
                                                        String qre1="select * from OHRequest_Queue_Data where OHCrane='C'";
                                                        Statement stre1=con.createStatement();
                                                        ResultSet rtre1=stre1.executeQuery(qre1);
                                                        if(rtre1.next())
                                                        {
                                                            STATUS="I";
                                                            isSuccess=true;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        else {
                                                            STATUS="";
                                                            isSuccess=false;
                                                            rtre1.close();
                                                            break;
                                                        }
                                                        //rtre1.close();
//                                                        STATUS="I";
//                                                        isSuccess=true;
//                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    STATUS="";
                                                    isSuccess=false;
                                                    break;
                                                }
                                            }
                                        }
                                        catch(Exception ee){
                                            System.out.println(ee.getMessage());
                                            STATUS="FAIL";
                                            isSuccess=false;
                                        }
                                    }
                                    else
                                    {
                                        isSuccess=false;
                                        STATUS="FAIL";
                                    }
                                }
                                catch (Exception ee){
                                    isSuccess=false;
                                    STATUS="FAIL";
                                    System.out.println(ee.getMessage());
                                }
                            }
                            catch (Exception e2){isSuccess=false;STATUS="FAIL";}
                        }
                        else
                        {
                            try
                            {
                                String query4 = "delete from OHRequest_Queue_Data where OHCrane='"+OH+"'";
                                Statement stmt = con.createStatement();
                                stmt.executeUpdate(query4);

                                String query = "update OHStatus_Data set statuscode='I' where OHCrane='"+OH+"'";
                                Statement st1 = con.createStatement();
                                st1.executeUpdate(query);
                            }
                            catch (Exception er){
                                System.out.println(er.toString());
                            }

                            isSuccess=false;STATUS="BUSY";
                        }
                    }
                    catch (Exception et){isSuccess=false;STATUS="FAIL";}
                }
            }
            return z;
        }

    }

    public void stop1(View view) {
        Intent intent = new Intent(afterRollDoffing.this, Page1.class);
        startActivity(intent);
      }


}


