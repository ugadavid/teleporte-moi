using TeleporteMoi;

internal static class PlacementTests
{
    private static void Check(bool success, string label)
    {
        if (!success) throw new Exception(label);
    }

    private static readonly Display Center = new(1,new(0,0,1921,1081),new(0,0,1921,1041),true,125);
    private static readonly Display Left = new(2,new(-1601,181,1601,901),new(-1560,181,1560,901),false,100);
    private static readonly Display Right = new(3,new(1921,-519,1081,1921),new(1921,-458,1081,1860),false,150);

    internal static void Run()
    {
        foreach (int count in new[] {1,2,3})
        {
            var fixture = new Fixture(count) { Screens = new[] {Center,Left,Right}.Take(count).ToList() };
            var session = new DesktopSession(fixture);
            var key = Fixture.Key(2);
            var view = session.Complete(session.Begin(true,key),fixture.Read(default))!;
            MoveResult Go(string mode, int screen)
            {
                var request = session.Prepare(session.Revision,view.Target!.Value,mode,screen)!;
                int revision = session.Begin(false,null);
                var result = Placement.Run(fixture,request,()=>true,default);
                view = session.Finish(revision,result)!;
                return result;
            }
            int center = count == 1 ? 1 : 2;
            var start = Position.Regular(new(-350,280,1000,600));
            Check(view.Target == 2 && !view.Controls.Undo, "départ");
            Check(session.Prepare(0,2,"bd",1)==null && session.Prepare(session.Revision,1,"bd",1)==null &&
                  session.Prepare(session.Revision,2,"bd",count+1)==null &&
                  session.Prepare(session.Revision,2,"arbitraire",1)==null, "intentions invalides");
            Check(!Go("space",center).Success && fixture.Writes == 0 && !view.Controls.Undo, "identique");
            var expected = new Dictionary<string,RectPx> {
                ["bq"]=new(0,0,961,1041), ["bd"]=new(961,0,960,1041),
                ["bs"]=new(0,0,1921,1041), ["bc"]=new(460,220,1000,600),
                ["wq"]=new(0,0,961,521), ["ws"]=new(961,0,960,521),
                ["wd"]=new(0,521,961,520), ["wf"]=new(961,521,960,520),
                ["tq"]=new(0,0,640,1041), ["ts"]=new(640,0,641,1041),
                ["td"]=new(1281,0,640,1041), ["tf"]=new(0,0,1281,1041), ["tg"]=new(640,0,1281,1041)
            };
            foreach (var (mode,rect) in expected)
            {
                Check(view.Controls.Previews[center+"-"+mode].Single() == new Part(center,rect),"aperçu "+mode);
                var move = Go(mode,center);
                Check(move.Success && move.Changed!.Visible == rect && move.Changed.Maximized == (mode=="bs"),mode);
                Check(Go("z",center).Changed == start && !view.Controls.Undo,"annulation "+mode);
            }
            Go("wd",center);
            Check(Go("bc",center).Changed!.Visible == new RectPx(480,260,961,520),"centrer un quart");
            Check(Go("bf",center).Changed == start,"référence initiale");
            Go("z",center); Go("z",center); Go("z",center);

            Check(Go("bs",center).Success && Go("bd",center).Success,"départ agrandi");
            var restored = Go("z",center);
            Check(restored.Changed == new Position(Center.Work,start.Normal,true),"restauration agrandie");
            Go("z",center);
            if (count >= 2)
            {
                Check(Go("bq",1).Changed!.Visible == new RectPx(-1560,181,780,901),"gauche négative");
                Check(Go("z",1).Changed == start,"retour du secondaire");
            }
            if (count == 3)
            {
                Check(Go("bd",3).Changed!.Visible == new RectPx(2462,-458,540,1860),"3 D");
                Check(Go("z",3).Changed == start,"3 D Z");
                var scaled = new RectPx(1724,42,563,1072);
                Check(Go("space",3).Changed!.Visible == scaled,"3 Espace");
                Check(Go("z",3).Changed == start,"3 Espace Z");
                Go("bs",2);
                Check(Go("space",3).Changed == new Position(Right.Work,scaled,true),"agrandie transposée");
                Go("z",3); Go("z",2);
            }

            var req = session.Prepare(session.Revision,2,"bd",center)!;
            int writes = fixture.Writes;
            Check(!Placement.Run(fixture,req,()=>false,default).Success && fixture.Writes==writes,"focus perdu");
            fixture.Available = false;
            Check(!Placement.Run(fixture,req,()=>true,default).Success && fixture.Writes==writes,"cible disparue");
            fixture.Available = true;
            fixture.Screens.RemoveAt(count-1);
            Check(!Placement.Run(fixture,req,()=>true,default).Success && fixture.Writes==writes,"écran retiré");
            fixture.Screens.Add(new[] { Center,Left,Right }[count-1]);
            fixture.Effect = (_,_)=>null;
            Check(!Go("bd",center).Success && !view.Controls.Undo,"refus");
            var partial = Position.Regular(new(42,35,800,412));
            fixture.Effect = (_,goal)=>goal == start ? goal : partial;
            Check(!Go("bd",center).Success && fixture.Positions[key] == start && !view.Controls.Undo,"rattrapage");
            fixture.Effect = (_,_)=>partial;
            Check(!Go("bd",center).Success && view.Controls.Undo,"résidu annulable");
            Check(!Go("z",center).Success && view.Controls.Undo,"Z refusé reste disponible");
            fixture.Effect = null;
            Check(Go("z",center).Changed == start,"nouvel essai");
            Go("bd",center);
            Check(session.Select(session.Revision,1),"autre homonyme");
            view = session.Redraw();
            Check(!view.Controls.Undo && Go("ws",center).Success,"pile séparée");
            view = session.Complete(session.Begin(true,key),fixture.Read(default))!;
            Check(view.Controls.Undo && Go("z",center).Changed==start,"pile au rappel");
            Go("bq",center);
            fixture.Positions[key] = partial;
            writes = fixture.Writes;
            Check(!Go("z",center).Success && !view.Controls.Undo && writes==fixture.Writes,"changement manuel");
            Reduced(count,center,expected);
            Console.WriteLine($"OK · {count} écran(s), 14 placements, Espace, aperçus, piles et refus");
        }
    }

    private static void Reduced(int count, int center, Dictionary<string,RectPx> expected)
    {
        var fixture = new Fixture(count) { Screens = new[] {Center,Left,Right}.Take(count).ToList() };
        var session = new DesktopSession(fixture);
        var normal = new RectPx(360,180,960,520);
        var outer = new RectPx(353,180,974,527);
        expected["bf"] = normal;
        expected["bc"] = new(480,260,960,520);
        foreach (bool max in new[] {false,true})
        {
            var key = Fixture.Key(max ? 5 : 10);
            var start = new Position(default,normal,false,outer,new(1,max));
            var view = session.Complete(session.Begin(true,key),fixture.Read(default))!;
            var id = view.Target!.Value;
            MoveResult Go(string mode,int screen)
            {
                var request = session.Prepare(session.Revision,id,mode,screen)!;
                var revision = session.Begin(false,null);
                var result = Placement.Run(fixture,request,()=>true,default);
                view = session.Finish(revision,result)!;
                return result;
            }
            void Back()
            {
                Check(Go("z",center).Changed == start && !view.Controls.Undo && view.Target == id &&
                    !view.Windows.Single(w=>w.Id==id).Parts.Any(),"retour réduit complet");
            }
            Check(view.Controls.Previews.Count == 15*count && !view.Controls.Undo,"aperçus disponibles");
            foreach (var (mode,rect) in expected)
            {
                Check(view.Controls.Previews[center+"-"+mode].Single() == new Part(center,rect),"aperçu réduit "+mode);
                var move = Go(mode,center);
                Check(move.Request.Before == start && move.Success && move.Changed!.Visible == rect &&
                    move.Changed.Maximized == (mode=="bs") && view.Controls.Undo,"réduite "+mode);
                Back();
            }
            Check(Go("space",center).Changed == new Position(max ? Center.Work : normal,normal,max,outer),"réveil");
            Back();
            var right = Go("bd",center).Changed;
            Check(Go("bq",center).Success && Go("z",center).Changed == right,"D Q Z");
            Back();
            if (count >= 2)
            {
                Check(Go("bd",1).Changed!.Visible == new RectPx(-780,181,780,901),"secondaire");
                Back();
            }
            if (count == 3)
            {
                Check(Go("bd",3).Changed!.Visible == new RectPx(2462,-458,540,1860),"réduite 3 D");
                Back();
                var scaled = new RectPx(2124,-136,540,929);
                Check(Go("space",3).Changed == new Position(max ? Right.Work : scaled,scaled,max),"réduite 3 Espace");
                Back();
            }
            else Check(session.Prepare(session.Revision,id,"bd",3)==null,"portrait absent");
            int writes = fixture.Writes;
            var req = session.Prepare(session.Revision,id,"bd",center)!;
            Check(!Placement.Run(fixture,req,()=>false,default).Success && writes==fixture.Writes,"réveil sans focus");
            var restored = Position.Regular(normal);
            fixture.Positions[key] = restored;
            Check(!Placement.Run(fixture,req,()=>true,default).Success && writes==fixture.Writes,"réveil manuel");
            fixture.Positions[key] = start;
            fixture.Effect = (_,goal)=>goal == start ? start : restored;
            Check(!Go("bd",center).Success && fixture.Positions[key] == start && fixture.Writes == writes+2 &&
                  !view.Controls.Undo,"refus après réveil et unique retour");
            fixture.Effect = (_,_)=>restored;
            Check(!Go("bd",center).Success && fixture.Writes == writes+4 && view.Controls.Undo,"résidu du réveil");
            fixture.Effect = null;
            Back();
            bool active = true;
            fixture.Effect = (_,_)=>{active=false; return restored;};
            writes = fixture.Writes;
            var residue = Placement.Run(fixture,req,()=>active,default);
            Check(!residue.Success && residue.Changed == restored && fixture.Writes==writes+1,"interruption après réveil");
            fixture.Effect = null;
        }
        Check(!Layout.Accessible([Center],new(default,normal,false,outer,new(3,false))),"écran inconnu");
        Check(!Layout.Accessible([Center],new(default,new(-5000,0,500,500),false,outer,new(1,false))),"hors écran");
        Console.WriteLine($"OK · {count} écran(s), réductions depuis normale et agrandie, 14 placements, retour et refus");
    }
}
