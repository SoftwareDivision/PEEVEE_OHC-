package com.bixolon.sample;

import android.os.AsyncTask;
import android.os.Bundle;
import android.os.Handler;
import android.os.Message;
import android.support.v4.app.Fragment;
import android.text.Layout;
import android.text.method.ScrollingMovementMethod;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AdapterView;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.TextView;
import android.widget.Toast;

import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;
import java.text.SimpleDateFormat;
import java.util.Calendar;

public class BarcodeFragment extends Fragment{

    private EditText editTextHeight;
    private EditText editTextWidth;
    private EditText editTextBarcodeData;
    private TextView deviceMessagesTextView;
    ConnectionClass connectionClass;

    private int spinnerAlignment = 0;
    private int spinnerSymbology = 0;
    private int spinnerHri = 0;

    public EditText srno;
    public EditText warpcount;
    public EditText weftcount;
    public EditText epi;
    public EditText ppi;
    Button btnadd,btnclr;
    public static BarcodeFragment newInstance() {
        BarcodeFragment fragment = new BarcodeFragment();
        Bundle args = new Bundle();
        fragment.setArguments(args);
        return fragment;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
    }

    @Override
    public View onCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_barcode, container, false);
        connectionClass = new ConnectionClass();

        srno = (EditText) view.findViewById(R.id.sortnoeditText);
        warpcount = (EditText) view.findViewById(R.id.waceditText);
        weftcount = (EditText) view.findViewById(R.id.weceditText);
        epi = (EditText) view.findViewById(R.id.EPIeditText);
        ppi = (EditText) view.findViewById(R.id.PPIeditText);
        btnadd=(Button) view.findViewById(R.id.btnadd);
        btnclr=(Button) view.findViewById(R.id.btnclr);

        btnclr.setOnClickListener(new View.OnClickListener(){
            @Override
            public void onClick(View V){
                srno.getText().clear();
                warpcount.getText().clear();
                weftcount.getText().clear();
                epi.getText().clear();
                ppi.getText().clear();
                }
        });

        btnadd.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                BarcodeFragment.DoLogin doLogin = new BarcodeFragment.DoLogin();
                doLogin.execute("");

                try {
                    Thread.sleep(5000);
                   srno.setText("");
                    warpcount.setText("");
                    weftcount.setText("");
                    epi.setText("");
                    ppi.setText("");
                }
                catch (Exception ee){}
            }
        });

        return view;
    }

    public void setDeviceLog(String data)
    {
        mHandler.obtainMessage(0, 0, 0, data).sendToTarget();
    }

    public final Handler mHandler = new Handler(new Handler.Callback()
    {
        @SuppressWarnings("unchecked")
        @Override
        public boolean handleMessage(Message msg)
        {
            switch (msg.what)
            {
                case 0:
                    deviceMessagesTextView.append((String)msg.obj + "\n");

                    Layout layout = deviceMessagesTextView.getLayout();
                    if (layout != null) {
                        int y = layout.getLineTop(
                                deviceMessagesTextView.getLineCount()) - deviceMessagesTextView.getHeight();
                        if (y > 0) {
                            deviceMessagesTextView.scrollTo(0, y);
                            deviceMessagesTextView.invalidate();
                        }
                    }
                    break;
            }
            return false;
        }
    });

    public class DoLogin extends AsyncTask<String,String,String>
    {
        String z = "";
        Boolean isSuccess = false;

        String sort = srno.getText().toString();
        String warp = warpcount.getText().toString();
        String weft = weftcount.getText().toString();
        String epi1 = epi.getText().toString();
        String ppi2 = ppi.getText().toString();

        String yr;
        @Override
        protected void onPreExecute() {

        }

        @Override
        protected void onPostExecute(String r) {
            Toast.makeText(getContext(),r,Toast.LENGTH_SHORT).show();

            if(isSuccess) {
                Toast.makeText(getContext(),r,Toast.LENGTH_SHORT).show();
            }

        }

        @Override
        protected String doInBackground(String... params) {



            if(sort.trim().equals("")|| warp.trim().equals("")|| weft.trim().equals("") || epi1.trim().equals("") || ppi2.trim().equals(""))
                z = "Please fill all the fields";
            else
            {
                try {
                    Connection con = connectionClass.CONN("PeeVeeTex");
                    Connection con1=connectionClass.CONN("PeeVeeTex");
                    if (con == null && con1==null) {
                        z = "not connected";
                    } else {

                        String query1 = "Select max(ID) as id from Article";
                        Statement stmt1 = con.createStatement();
                        ResultSet rs =stmt1.executeQuery(query1);
                        int id=0;
                        if(rs.next()){
                            id=rs.getInt(1);
                            id+=1;
                            try {

                                String query2 = "insert into Article(ID,Sort_no,Warp_count,Weft_count,EPI,PPI,DateRif,Send) values("+id+",'"+sort+"','"+warp+"','"+weft+"','"+epi1+"','"+ppi2+"','09/02/2019','1')";
                                Statement stmt2 = con1.createStatement();
                                stmt2.executeUpdate(query2);
                                z="Sort added to master successfully!!!";
                            }
                            catch (Exception ex)
                            {
                                isSuccess = false;
                                z = ex.toString();
                            }
                            }
                            else
                            {
                                z="Problem while adding sort!";
                            }
                        }
                    }
                catch (Exception ex)
                {
                    isSuccess = false;
                    z = ex.toString();
                }
            }
            return z;
        }


    }
}
