const { chromium } = require('playwright');
const fs = require('fs');
const path = require('path');
require('dotenv').config();

const OUTPUT_FILE = 'trend.json';

async function scrapeReddit() {
    console.log('Starting Reddit scrape...');
    const browser = await chromium.launch({ headless: true });
    const page = await browser.newPage();
    
    // Fallback topics if scraping fails or is blocked
    let trends = [];

    try {
        // Navigating to r/programming hot
        await page.goto('https://www.reddit.com/r/programming/hot/', { waitUntil: 'networkidle' });
        
        // Simple selector strategy - adjust based on Reddit's dynamic classes if needed
        // Looking for post titles. This is brittle and might need updates.
        // Using a more generic approach for "shreddit-post" if standard layout
        
        const posts = await page.evaluate(() => {
            const results = [];
            const articles = document.querySelectorAll('shreddit-post');
            
            for (let i = 0; i < 3 && i < articles.length; i++) {
                const article = articles[i];
                const title = article.getAttribute('post-title') || article.querySelector('[slot="title"]')?.innerText;
                const permalink = article.getAttribute('permalink');
                const url = permalink ? `https://www.reddit.com${permalink}` : null;
                
                if (title && url) {
                    results.push({
                        title: title.trim(),
                        summary: `Trending discussion on r/programming: ${title.trim()}`,
                        url: url
                    });
                }
            }
            return results;
        });

        trends = posts;
        
        if (trends.length === 0) {
            console.log('No posts found via selectors. Using fallback mock data for demo purposes.');
            trends = [
                { title: ".NET 9 Performance Improvements", summary: "Deep dive into the new JIT optimizations in .NET 9.", url: "https://reddit.com/r/programming" },
                { title: "The State of AI Agents in 2026", summary: "How autonomous agents are reshaping dev workflows.", url: "https://reddit.com/r/programming" },
                { title: "Rust vs C++: The Eternal War", summary: "New safety features in C++26 challenge Rust's dominance.", url: "https://reddit.com/r/programming" }
            ];
        }

    } catch (error) {
        console.error('Error scraping Reddit:', error);
    } finally {
        await browser.close();
    }

    fs.writeFileSync(OUTPUT_FILE, JSON.stringify(trends, null, 2));
    console.log(`Saved ${trends.length} trends to ${OUTPUT_FILE}`);
}

scrapeReddit();
