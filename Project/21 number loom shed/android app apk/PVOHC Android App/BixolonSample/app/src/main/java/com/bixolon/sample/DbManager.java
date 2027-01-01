package com.bixolon.sample;

import android.content.ContentValues;
import android.content.Context;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteOpenHelper;
import android.os.Environment;

public class DbManager extends SQLiteOpenHelper {

    private static final String dbname=Environment.getExternalStorageDirectory()+"/DB/PVOHC.db";

    public DbManager(Context context) {

        super(context,dbname, null, 1);
    }

    @Override
    public void onCreate(SQLiteDatabase db) {}
    @Override
    public void onUpgrade(SQLiteDatabase db, int oldVersion, int newVersion){}

    public Cursor get_LOOM_POS(String loom,String crane)
    {
        SQLiteDatabase db = this.getReadableDatabase();
        Cursor c = db.rawQuery("SELECT pos from LoomMaster where loom='"+loom+"' and crane='"+crane+"'", null);
        return c;
    }

}
