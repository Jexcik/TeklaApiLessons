using System.Collections.Generic;
using TeklaApi2024;
using TSM = Tekla.Structures.Model;
using TSG = Tekla.Structures.Geometry3d;
using System.Collections;
using System;

namespace GirderSystemProject;

internal class GirderParameters : IGirderParameters
{
    public struct BeamParameters : IParameters
    {
        public string Name { get; set; }
        public string Material { get; set; }
        public string Profile { get; set; }
        public string Color { get; set; }
    }

    public IParameters PrimaryBeam { get; set; }
    public IParameters SecondaryBeam { get; set; }
    public ArrayList Points { get; set; }
    public double Width { get; set; }
    public double Step { get; set; }
    public int ConnectionNumber { get; set; }

    public GirderParameters(double width, double step, string primaryProfile,
        string secondaryProfile, string material, ArrayList points,
        int connectionNumber)
    {
        PrimaryBeam = new BeamParameters()
        {
            Name = "GeneralBeam",
            Material = material,
            Color = "2",
            Profile = primaryProfile
        };

        SecondaryBeam = new BeamParameters()
        {
            Name = "StepBeam",
            Material = material,
            Color = "20",
            Profile = secondaryProfile
        };
        Points = points;
        Width = width;
        Step = step;
        ConnectionNumber = connectionNumber;
    }
}

internal class GirderSystem
{
    private int connectionNumber;
    public List<Beam> Beams { get; set; } = [];
    public double Width { get; set; }
    public double Step { get; set; }
    public double Length { get; set; }
    public TSM.TransformationPlane TransformationPlane { get; set; }

    public GirderSystem(IGirderParameters parameters)
    {
        Width = parameters.Width;
        Step = parameters.Step;
        Length = CalculateLength(parameters.Points);
        connectionNumber = parameters.ConnectionNumber;
        TransformationPlane = CreateTransformationPlane(parameters.Points);
        GenerateGirder(parameters);
    }

    private void GenerateGirder(IGirderParameters parameters)
    {
        //Создаем две опорных балки нашей площадки
        Beam generalFirstBeam = new(new TSG.Point(), new TSG.Point(Length, 0, 0));
        Beam generalSecondBeam = new(new TSG.Point(0, Width, 0), new TSG.Point(Length, Width, 0));
        generalFirstBeam.Name = parameters.PrimaryBeam.Name;
        generalFirstBeam.Material = parameters.PrimaryBeam.Material;
        generalFirstBeam.Profile = parameters.PrimaryBeam.Profile;
        generalFirstBeam.Color = parameters.PrimaryBeam.Color;
        generalSecondBeam.Name = parameters.PrimaryBeam.Name;
        generalSecondBeam.Material = parameters.PrimaryBeam.Material;
        generalSecondBeam.Profile = parameters.PrimaryBeam.Profile;
        generalSecondBeam.Color = parameters.PrimaryBeam.Color;
        Beams.Add(generalFirstBeam);
        Beams.Add(generalSecondBeam);
        AddStepBeams(parameters);
    }

    private void AddStepBeams(IGirderParameters parameters)
    {
        double count = Math.Floor(Length / Step);
        double startPosition = 0;
        if (Length - (count * Step) > 0)
            startPosition = (Length - (count * Step)) / 2;
        else
            count += 1;

        for (int i = 0; i < count; i++)
        {
            Beam b = new Beam(new TSG.Point(startPosition, 0, 0), new TSG.Point(startPosition, Width, 0));
            b.Name = parameters.SecondaryBeam.Name;
            b.Profile = parameters.SecondaryBeam.Profile;
            b.Material = parameters.SecondaryBeam.Material;
            b.Color = parameters.SecondaryBeam.Color;

            Beams.Add(b);
            startPosition += Step;
        }
    }

    private TSM.TransformationPlane CreateTransformationPlane(ArrayList points)
    {
        TSG.Point p1 = points[0] as TSG.Point;
        TSG.Point p2 = points[1] as TSG.Point;
        TSG.Vector vX = new TSG.Vector(p2.X - p1.X, p2.Y - p1.Y, p2.Z - p1.Z);
        vX.Normalize();
        TSG.Vector vZ = new TSG.Vector(0, 0, 1);
        TSG.Vector vY = vZ.Cross(vX);
        return new TSM.TransformationPlane(p1, vX, vY); ;
    }

    private double CalculateLength(ArrayList points)
    {
        TSG.Point p1 = points[0] as TSG.Point;
        TSG.Point p2 = points[1] as TSG.Point;
        double length = Math.Sqrt(Math.Pow((p2.X - p1.X), 2) + Math.Pow(p2.Y - p1.Y, 2));
        return length;
    }

    public void Insert()
    {
        Beams.ForEach(b => b.Insert());
        CreateConnections();
    }

    private void CreateConnections()
    {
        TSM.Beam b1 = Beams[0].GetBeam();
        TSM.Beam b2 = Beams[1].GetBeam();
        TSM.Connection connection = new TSM.Connection();
        connection.Name = "Beam to beam connection";
        connection.Number = connectionNumber;
        connection.LoadAttributesFromFile("standard");
        connection.UpVector = new TSG.Vector(0, 0, 1);
        connection.PositionType = Tekla.Structures.PositionTypeEnum.COLLISION_PLANE;
        for (int c = 2; c < Beams.Count; c++)
        {
            TSM.Beam b = Beams[c].GetBeam();
            connection.SetPrimaryObject(b1);
            connection.SetSecondaryObject(b);
            connection.Insert();
            connection.SetPrimaryObject(b2);
            connection.Insert();
        }
    }
}