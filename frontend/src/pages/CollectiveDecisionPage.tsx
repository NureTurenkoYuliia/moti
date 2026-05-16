import { useEffect, useState } from "react";
import {
  generateBorda,
  generateSimpson,
  getBorda,
  getSimpson,
  getVotingProfile,
  generateWeightedBorda,
  getWeightedBorda,
} from "../api/api";
import "../styles/collective.css";

const CollectiveDecisionPage = () => {
  const [votingProfile, setVotingProfile] = useState<any[]>([]);

  const [borda, setBorda] = useState<any[]>([]);
  const [simpson, setSimpson] = useState<any[]>([]);
  const [weightedBorda, setWeightedBorda] = useState<any[]>([]);

  useEffect(() => {
    loadVotingProfile();
    loadBorda();
    loadSimpson();
    loadWeightedBorda();
  }, []);

  const loadVotingProfile = async () => {
    const response = await getVotingProfile();

    setVotingProfile(response.data);
  };

  const loadBorda = async () => {
    const response = await getBorda();

    setBorda(response.data);
  };

  const loadSimpson = async () => {
    const response = await getSimpson();

    setSimpson(response.data);
  };

  const loadWeightedBorda = async () => {
    const response = await getWeightedBorda();

    setWeightedBorda(response.data);
  };

  const handleGenerateBorda = async () => {
    await generateBorda();
    await loadBorda();
  };

  const handleGenerateSimpson = async () => {
    await generateSimpson();
    await loadSimpson();
  };

  const handleGenerateWeightedBorda = async () => {
    await generateWeightedBorda();

    await loadWeightedBorda();
  };

  return (
    <div className="collective-container">
      <div className="collective-card">
        <h2>Collective Decision Making</h2>

        <h3>Voting Profile</h3>

        <table>
          <thead>
            <tr>
              <th>LPR</th>

              <th>1</th>
              <th>2</th>
              <th>3</th>
              <th>4</th>
              <th>5</th>
              <th>6</th>
            </tr>
          </thead>

          <tbody>
            {votingProfile.map((item, index) => (
              <tr key={index}>
                <td>{item.lprName}</td>

                {item.alternatives.map((alt: string, i: number) => (
                  <td key={i}>{alt}</td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>

        <div className="buttons">
          <button onClick={handleGenerateBorda}>Generate Borda</button>
          <button onClick={handleGenerateWeightedBorda}>{" "}
            Generate Weighted Borda
          </button>
          <button onClick={handleGenerateSimpson}>Generate Simpson</button>
        </div>

        <h3>Borda Result</h3>

        <table>
          <thead>
            <tr>
              <th>Rank</th>
              <th>Alternative</th>
              <th>Score</th>
            </tr>
          </thead>

          <tbody>
            {borda.map((item, index) => (
              <tr key={index}>
                <td>{item.rank}</td>
                <td>{item.alternativeName}</td>
                <td>{item.score}</td>
              </tr>
            ))}
          </tbody>
        </table>

        <h3>Weighted Borda Result</h3>

        <table>
          <thead>
            <tr>
              <th>Rank</th>
              <th>Alternative</th>
              <th>Score</th>
            </tr>
          </thead>

          <tbody>
            {weightedBorda.map((item, index) => (
              <tr key={index}>
                <td>{item.rank}</td>
                <td>{item.alternativeName}</td>
                <td>{item.score}</td>
              </tr>
            ))}
          </tbody>
        </table>

        <h3>Simpson Result</h3>

        <table>
          <thead>
            <tr>
              <th>Rank</th>
              <th>Alternative</th>
              <th>Worst Defeat</th>
            </tr>
          </thead>

          <tbody>
            {simpson.map((item, index) => (
              <tr key={index}>
                <td>{item.rank}</td>
                <td>{item.alternativeName}</td>
                <td>{item.worstDefeat}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default CollectiveDecisionPage;
